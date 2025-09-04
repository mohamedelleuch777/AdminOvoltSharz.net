namespace AdminPanel.Constants;

public static class ApplicationConstants
{
    public static class Roles
    {
        public const string SuperAdmin = "super_admin";
        public const string Admin = "admin";
        public const string BrandManager = "brand_manager";
        public const string ProductManager = "product_manager";
        public const string SalesManager = "sales_manager";
        public const string Editor = "editor";
        public const string Support = "support";
        public const string Analyst = "analyst";
    }

    public static class Permissions
    {
        // Content permissions
        public const string ContentOvoltCreate = "content.ovolt.create";
        public const string ContentOvoltEdit = "content.ovolt.edit";
        public const string ContentOvoltDelete = "content.ovolt.delete";
        public const string ContentSharzCreate = "content.sharz.create";
        public const string ContentSharzEdit = "content.sharz.edit";
        public const string ContentSharzDelete = "content.sharz.delete";

        // Product permissions
        public const string ProductsCreate = "products.create";
        public const string ProductsEdit = "products.edit";
        public const string ProductsDelete = "products.delete";
        public const string ProductsManage = "products.manage";

        // Quote permissions
        public const string QuotesView = "quotes.view";
        public const string QuotesCreate = "quotes.create";
        public const string QuotesEdit = "quotes.edit";
        public const string QuotesApprove = "quotes.approve";

        // Customer permissions
        public const string CustomersView = "customers.view";
        public const string CustomersCreate = "customers.create";
        public const string CustomersEdit = "customers.edit";
        public const string CustomersDelete = "customers.delete";

        // Station permissions
        public const string StationsView = "stations.view";
        public const string StationsCreate = "stations.create";
        public const string StationsEdit = "stations.edit";
        public const string StationsDelete = "stations.delete";

        // Form permissions
        public const string FormsOvoltView = "forms.ovolt.view";
        public const string FormsOvoltManage = "forms.ovolt.manage";
        public const string FormsSharzView = "forms.sharz.view";
        public const string FormsSharzManage = "forms.sharz.manage";

        // Analytics permissions
        public const string AnalyticsOvoltView = "analytics.ovolt.view";
        public const string AnalyticsSharzView = "analytics.sharz.view";
        public const string AnalyticsCrossBrandView = "analytics.cross_brand.view";

        // System permissions
        public const string UsersManage = "users.manage";
        public const string SystemSettings = "system.settings";
    }

    public static class Brands
    {
        public const string Ovolt = "ovolt";
        public const string Sharz = "sharz";
    }

    public static class FormTypes
    {
        public const string Contact = "contact";
        public const string Fleet = "fleet";
        public const string Investment = "investment";
        public const string CallRequest = "call_request";
        public const string SolutionInquiry = "solution_inquiry";
        public const string QuoteRequest = "quote_request";
    }

    public static class FormStatuses
    {
        public const string New = "new";
        public const string Assigned = "assigned";
        public const string InProgress = "in_progress";
        public const string Resolved = "resolved";
        public const string Closed = "closed";
    }

    public static class ProductStatuses
    {
        public const string Draft = "draft";
        public const string Active = "active";
        public const string Discontinued = "discontinued";
    }

    public static class StationStatuses
    {
        public const string Operational = "operational";
        public const string Maintenance = "maintenance";
        public const string Offline = "offline";
        public const string UnderConstruction = "under_construction";
    }
}