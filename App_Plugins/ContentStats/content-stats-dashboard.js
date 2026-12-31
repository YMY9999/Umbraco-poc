import { UmbLitElement } from '@umbraco-cms/backoffice/lit-element';
import { html, svg, css } from '@umbraco-cms/backoffice/external/lit';
import { umbHttpClient } from '@umbraco-cms/backoffice/http-client';
import { tryExecute } from '@umbraco-cms/backoffice/resources';

class ContentStatsDashboard extends UmbLitElement {
  // When one of these changes, the dashboard draws itself again.
  static properties = {
    _stats: { state: true },
    _failed: { state: true },
  };

  // Runs when the dashboard opens.
  connectedCallback() {
    super.connectedCallback();
    this.#load();
  }

  // Asks our C# controller for the numbers.
  async #load() {
    this._failed = false;

    const { data } = await tryExecute(
      this,
      umbHttpClient.get({
        url: '/umbraco/management/api/v1/content-stats',
        security: [{ scheme: 'bearer', type: 'http' }],
      }),
    );

    this._stats = data;
    this._failed = !data;
  }

  // What the editor sees.
  render() {
    if (this._failed) return html`<p>The numbers could not be loaded.</p>`;
    if (!this._stats) return html`<uui-loader></uui-loader>`;

    const { published, unpublished, total } = this._stats;

    return html`
      <div class="layout">
        <uui-box headline="Published content">
          <uui-button slot="header-actions" look="secondary" label="Refresh" @click=${this.#load}>Refresh</uui-button>
          ${this.#renderChart(published, unpublished, total)}
        </uui-box>

        <div class="cards">
          ${this.#renderCard('published', 'Published', 'Visible on the website', published)}
          ${this.#renderCard('unpublished', 'Unpublished', 'Saved, but not visible yet', unpublished)}
          ${this.#renderCard('total', 'Total', 'All content, without the Recycle Bin', total)}
        </div>
      </div>
    `;
  }

  // The ring. Its full length is 100, so each part's length is its percentage.
  #renderChart(published, unpublished, total) {
    const share = total ? (published / total) * 100 : 0;
    const percent = Math.floor(share); // never shows 100% while something is unpublished

    return html`
      <div class="chart">
        <svg viewBox="0 0 200 200" role="img" aria-label="${published} published, ${unpublished} unpublished">
          <circle class="track" cx="100" cy="100" r="84"></circle>
          ${this.#renderPart('published', 'Published', published, total, 0)}
          ${this.#renderPart('unpublished', 'Unpublished', unpublished, total, share)}
        </svg>
        <div class="chart-text">
          <strong>${percent}%</strong>
          <span>published</span>
        </div>
      </div>
    `;
  }

  // One coloured part of the ring. "start" is where it begins, from 0 to 100.
  #renderPart(type, label, value, total, start) {
    if (!value) return '';

    const gap = value === total ? -1 : 1; // space between two colours, or a small overlap to close a full ring
    const length = Math.max((value / total) * 100 - gap, 0.5);

    return svg`
      <circle class="part ${type}" cx="100" cy="100" r="84" pathLength="100"
        stroke-dasharray="${length} 100" stroke-dashoffset="${-start}">
        <title>${label}: ${value} of ${total}</title>
      </circle>`;
  }

  // One number card. The coloured line matches the colour in the ring.
  #renderCard(type, label, description, value) {
    return html`
      <div class="card ${type}">
        <div>
          <h3>${label}</h3>
          <p>${description}</p>
        </div>
        <strong>${value}</strong>
      </div>
    `;
  }

  static styles = css`
    :host { display: block; padding: 24px; --published: #2a78d6; --unpublished: #d9730d; }

    .layout { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 24px; max-width: 1000px; }

    .chart { position: relative; max-width: 260px; margin: 8px auto; }
    .chart svg { display: block; width: 100%; overflow: visible; }
    circle { fill: none; stroke-width: 20; }
    .track { stroke: var(--uui-color-divider-emphasis); opacity: .35; }
    .part { transform: rotate(-90deg); transform-origin: 100px 100px; transition: stroke-width .2s; }
    .part:hover { stroke-width: 26; }
    .part.published { stroke: var(--published); }
    .part.unpublished { stroke: var(--unpublished); }
    .chart-text { position: absolute; inset: 0; display: grid; place-content: center; text-align: center; pointer-events: none; }
    .chart-text strong { font-size: 3rem; line-height: 1.1; }
    .chart-text span { color: var(--uui-color-text-alt); }

    .cards { display: grid; gap: 16px; }
    .card { display: flex; align-items: center; justify-content: space-between; gap: 16px; padding: 16px 24px; background: var(--uui-color-surface); border-radius: var(--uui-border-radius); box-shadow: var(--uui-shadow-depth-1); border-inline-start: 6px solid var(--uui-color-border-emphasis); }
    .card.published { border-inline-start-color: var(--published); }
    .card.unpublished { border-inline-start-color: var(--unpublished); }
    .card h3 { margin: 0; font-size: 1rem; }
    .card p { margin: 4px 0 0; color: var(--uui-color-text-alt); }
    .card strong { font-size: 2.25rem; line-height: 1; }
  `;
}

customElements.define('content-stats-dashboard', ContentStatsDashboard);
