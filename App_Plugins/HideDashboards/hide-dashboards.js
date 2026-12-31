// Runs once when the backoffice opens.
export const onInit = (host, extensionRegistry) => {
  extensionRegistry.exclude('Umb.Dashboard.UmbracoNews'); // Welcome to Umbraco
};
