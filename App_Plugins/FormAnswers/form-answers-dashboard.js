import { UmbLitElement } from '@umbraco-cms/backoffice/lit-element';
import { html, css } from '@umbraco-cms/backoffice/external/lit';
import { umbHttpClient } from '@umbraco-cms/backoffice/http-client';
import { tryExecute } from '@umbraco-cms/backoffice/resources';

class FormAnswersDashboard extends UmbLitElement {
  // When one of these changes, the dashboard draws itself again.
  static properties = {
    _forms: { state: true },
    _failed: { state: true },
  };

  // Runs when the dashboard opens.
  connectedCallback() {
    super.connectedCallback();
    this.#load();
  }

  // Asks our C# controller for the answers.
  async #load() {
    this._failed = false;

    const { data } = await tryExecute(
      this,
      umbHttpClient.get({
        url: '/umbraco/management/api/v1/form-answers',
        security: [{ scheme: 'bearer', type: 'http' }],
      }),
    );

    this._forms = data;
    this._failed = !data;
  }

  // What the editor sees.
  render() {
    if (this._failed) return html`<p>The answers could not be loaded.</p>`;
    if (!this._forms) return html`<uui-loader></uui-loader>`;

    return html`
      <div class="top">
        <p>${this._forms.length ? 'The newest 100 forms, newest first.' : 'Nobody has sent a form yet.'}</p>
        <uui-button look="secondary" label="Refresh" @click=${this.#load}>Refresh</uui-button>
      </div>
      ${this._forms.map((form) => this.#renderForm(form))}
    `;
  }

  // One box for each form a visitor sent.
  #renderForm(form) {
    return html`
      <uui-box headline=${form.formName}>
        <span slot="header-actions">${new Date(form.sentAt).toLocaleString()}</span>
        <dl>
          ${form.answers.map((answer) => html`
            <dt dir="auto">${answer.label}</dt>
            <dd dir="auto">${answer.value || '–'}</dd>
          `)}
        </dl>
      </uui-box>
    `;
  }

  static styles = css`
    :host { display: block; max-width: 900px; padding: 24px; }
    .top { display: flex; align-items: center; justify-content: space-between; margin-bottom: 16px; }
    .top p { margin: 0; }
    uui-box { margin-bottom: 16px; }
    dl { display: grid; grid-template-columns: minmax(120px, 1fr) 3fr; gap: 8px 24px; margin: 0; }
    dt, dd { text-align: left; }
    dt { font-weight: bold; }
    dd { margin: 0; white-space: pre-line; overflow-wrap: anywhere; }
  `;
}

customElements.define('form-answers-dashboard', FormAnswersDashboard);
