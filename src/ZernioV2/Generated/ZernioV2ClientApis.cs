namespace Zernio.V2
{
    public sealed partial class ZernioV2Client
    {
        private Zernio.V2.Api.APIKeysApi _APIKeysApi;

        public Zernio.V2.Api.APIKeysApi APIKeys => _APIKeysApi ??= new Zernio.V2.Api.APIKeysApi(HttpClient, Configuration);

        private Zernio.V2.Api.AccountGroupsApi _AccountGroupsApi;

        public Zernio.V2.Api.AccountGroupsApi AccountGroups => _AccountGroupsApi ??= new Zernio.V2.Api.AccountGroupsApi(HttpClient, Configuration);

        private Zernio.V2.Api.AccountsApi _AccountsApi;

        public Zernio.V2.Api.AccountsApi Accounts => _AccountsApi ??= new Zernio.V2.Api.AccountsApi(HttpClient, Configuration);

        private Zernio.V2.Api.AddressBookApi _AddressBookApi;

        public Zernio.V2.Api.AddressBookApi AddressBook => _AddressBookApi ??= new Zernio.V2.Api.AddressBookApi(HttpClient, Configuration);

        private Zernio.V2.Api.AdsApi _AdsApi;

        public Zernio.V2.Api.AdsApi Ads => _AdsApi ??= new Zernio.V2.Api.AdsApi(HttpClient, Configuration);

        private Zernio.V2.Api.AppStoreApi _AppStoreApi;

        public Zernio.V2.Api.AppStoreApi AppStore => _AppStoreApi ??= new Zernio.V2.Api.AppStoreApi(HttpClient, Configuration);

        private Zernio.V2.Api.AuthApi _AuthApi;

        public Zernio.V2.Api.AuthApi Auth => _AuthApi ??= new Zernio.V2.Api.AuthApi(HttpClient, Configuration);

        private Zernio.V2.Api.AutomationsApi _AutomationsApi;

        public Zernio.V2.Api.AutomationsApi Automations => _AutomationsApi ??= new Zernio.V2.Api.AutomationsApi(HttpClient, Configuration);

        private Zernio.V2.Api.BalanceApi _BalanceApi;

        public Zernio.V2.Api.BalanceApi Balance => _BalanceApi ??= new Zernio.V2.Api.BalanceApi(HttpClient, Configuration);

        private Zernio.V2.Api.BlogsApi _BlogsApi;

        public Zernio.V2.Api.BlogsApi Blogs => _BlogsApi ??= new Zernio.V2.Api.BlogsApi(HttpClient, Configuration);

        private Zernio.V2.Api.BrandedCallingApi _BrandedCallingApi;

        public Zernio.V2.Api.BrandedCallingApi BrandedCalling => _BrandedCallingApi ??= new Zernio.V2.Api.BrandedCallingApi(HttpClient, Configuration);

        private Zernio.V2.Api.BroadcastsApi _BroadcastsApi;

        public Zernio.V2.Api.BroadcastsApi Broadcasts => _BroadcastsApi ??= new Zernio.V2.Api.BroadcastsApi(HttpClient, Configuration);

        private Zernio.V2.Api.BusinessAgentApi _BusinessAgentApi;

        public Zernio.V2.Api.BusinessAgentApi BusinessAgent => _BusinessAgentApi ??= new Zernio.V2.Api.BusinessAgentApi(HttpClient, Configuration);

        private Zernio.V2.Api.CRMRecordsApi _CRMRecordsApi;

        public Zernio.V2.Api.CRMRecordsApi CRMRecords => _CRMRecordsApi ??= new Zernio.V2.Api.CRMRecordsApi(HttpClient, Configuration);

        private Zernio.V2.Api.CalendarEventsApi _CalendarEventsApi;

        public Zernio.V2.Api.CalendarEventsApi CalendarEvents => _CalendarEventsApi ??= new Zernio.V2.Api.CalendarEventsApi(HttpClient, Configuration);

        private Zernio.V2.Api.CalendarsApi _CalendarsApi;

        public Zernio.V2.Api.CalendarsApi Calendars => _CalendarsApi ??= new Zernio.V2.Api.CalendarsApi(HttpClient, Configuration);

        private Zernio.V2.Api.CallsApi _CallsApi;

        public Zernio.V2.Api.CallsApi Calls => _CallsApi ??= new Zernio.V2.Api.CallsApi(HttpClient, Configuration);

        private Zernio.V2.Api.CommentsApi _CommentsApi;

        public Zernio.V2.Api.CommentsApi Comments => _CommentsApi ??= new Zernio.V2.Api.CommentsApi(HttpClient, Configuration);

        private Zernio.V2.Api.CommerceApi _CommerceApi;

        public Zernio.V2.Api.CommerceApi Commerce => _CommerceApi ??= new Zernio.V2.Api.CommerceApi(HttpClient, Configuration);

        private Zernio.V2.Api.ConnectedAppsApi _ConnectedAppsApi;

        public Zernio.V2.Api.ConnectedAppsApi ConnectedApps => _ConnectedAppsApi ??= new Zernio.V2.Api.ConnectedAppsApi(HttpClient, Configuration);

        private Zernio.V2.Api.ConnectionsApi _ConnectionsApi;

        public Zernio.V2.Api.ConnectionsApi Connections => _ConnectionsApi ??= new Zernio.V2.Api.ConnectionsApi(HttpClient, Configuration);

        private Zernio.V2.Api.ContactsApi _ContactsApi;

        public Zernio.V2.Api.ContactsApi Contacts => _ContactsApi ??= new Zernio.V2.Api.ContactsApi(HttpClient, Configuration);

        private Zernio.V2.Api.ConversationsApi _ConversationsApi;

        public Zernio.V2.Api.ConversationsApi Conversations => _ConversationsApi ??= new Zernio.V2.Api.ConversationsApi(HttpClient, Configuration);

        private Zernio.V2.Api.CreatorPortalApi _CreatorPortalApi;

        public Zernio.V2.Api.CreatorPortalApi CreatorPortal => _CreatorPortalApi ??= new Zernio.V2.Api.CreatorPortalApi(HttpClient, Configuration);

        private Zernio.V2.Api.CreatorsApi _CreatorsApi;

        public Zernio.V2.Api.CreatorsApi Creators => _CreatorsApi ??= new Zernio.V2.Api.CreatorsApi(HttpClient, Configuration);

        private Zernio.V2.Api.DiscordApi _DiscordApi;

        public Zernio.V2.Api.DiscordApi Discord => _DiscordApi ??= new Zernio.V2.Api.DiscordApi(HttpClient, Configuration);

        private Zernio.V2.Api.EmailApi _EmailApi;

        public Zernio.V2.Api.EmailApi Email => _EmailApi ??= new Zernio.V2.Api.EmailApi(HttpClient, Configuration);

        private Zernio.V2.Api.ExternalPostsApi _ExternalPostsApi;

        public Zernio.V2.Api.ExternalPostsApi ExternalPosts => _ExternalPostsApi ??= new Zernio.V2.Api.ExternalPostsApi(HttpClient, Configuration);

        private Zernio.V2.Api.FeedbackApi _FeedbackApi;

        public Zernio.V2.Api.FeedbackApi Feedback => _FeedbackApi ??= new Zernio.V2.Api.FeedbackApi(HttpClient, Configuration);

        private Zernio.V2.Api.FilesApi _FilesApi;

        public Zernio.V2.Api.FilesApi Files => _FilesApi ??= new Zernio.V2.Api.FilesApi(HttpClient, Configuration);

        private Zernio.V2.Api.GoogleBusinessApi _GoogleBusinessApi;

        public Zernio.V2.Api.GoogleBusinessApi GoogleBusiness => _GoogleBusinessApi ??= new Zernio.V2.Api.GoogleBusinessApi(HttpClient, Configuration);

        private Zernio.V2.Api.IMessageApi _IMessageApi;

        public Zernio.V2.Api.IMessageApi IMessage => _IMessageApi ??= new Zernio.V2.Api.IMessageApi(HttpClient, Configuration);

        private Zernio.V2.Api.JobsApi _JobsApi;

        public Zernio.V2.Api.JobsApi Jobs => _JobsApi ??= new Zernio.V2.Api.JobsApi(HttpClient, Configuration);

        private Zernio.V2.Api.LogsApi _LogsApi;

        public Zernio.V2.Api.LogsApi Logs => _LogsApi ??= new Zernio.V2.Api.LogsApi(HttpClient, Configuration);

        private Zernio.V2.Api.MediaApi _MediaApi;

        public Zernio.V2.Api.MediaApi Media => _MediaApi ??= new Zernio.V2.Api.MediaApi(HttpClient, Configuration);

        private Zernio.V2.Api.MentionsApi _MentionsApi;

        public Zernio.V2.Api.MentionsApi Mentions => _MentionsApi ??= new Zernio.V2.Api.MentionsApi(HttpClient, Configuration);

        private Zernio.V2.Api.MetricsApi _MetricsApi;

        public Zernio.V2.Api.MetricsApi Metrics => _MetricsApi ??= new Zernio.V2.Api.MetricsApi(HttpClient, Configuration);

        private Zernio.V2.Api.NotificationsApi _NotificationsApi;

        public Zernio.V2.Api.NotificationsApi Notifications => _NotificationsApi ??= new Zernio.V2.Api.NotificationsApi(HttpClient, Configuration);

        private Zernio.V2.Api.OperationsApi _OperationsApi;

        public Zernio.V2.Api.OperationsApi Operations => _OperationsApi ??= new Zernio.V2.Api.OperationsApi(HttpClient, Configuration);

        private Zernio.V2.Api.PayoutsApi _PayoutsApi;

        public Zernio.V2.Api.PayoutsApi Payouts => _PayoutsApi ??= new Zernio.V2.Api.PayoutsApi(HttpClient, Configuration);

        private Zernio.V2.Api.PhoneNumbersApi _PhoneNumbersApi;

        public Zernio.V2.Api.PhoneNumbersApi PhoneNumbers => _PhoneNumbersApi ??= new Zernio.V2.Api.PhoneNumbersApi(HttpClient, Configuration);

        private Zernio.V2.Api.PostsApi _PostsApi;

        public Zernio.V2.Api.PostsApi Posts => _PostsApi ??= new Zernio.V2.Api.PostsApi(HttpClient, Configuration);

        private Zernio.V2.Api.ProfilesApi _ProfilesApi;

        public Zernio.V2.Api.ProfilesApi Profiles => _ProfilesApi ??= new Zernio.V2.Api.ProfilesApi(HttpClient, Configuration);

        private Zernio.V2.Api.QueuesApi _QueuesApi;

        public Zernio.V2.Api.QueuesApi Queues => _QueuesApi ??= new Zernio.V2.Api.QueuesApi(HttpClient, Configuration);

        private Zernio.V2.Api.RCSApi _RCSApi;

        public Zernio.V2.Api.RCSApi RCS => _RCSApi ??= new Zernio.V2.Api.RCSApi(HttpClient, Configuration);

        private Zernio.V2.Api.RedditApi _RedditApi;

        public Zernio.V2.Api.RedditApi Reddit => _RedditApi ??= new Zernio.V2.Api.RedditApi(HttpClient, Configuration);

        private Zernio.V2.Api.ReviewsApi _ReviewsApi;

        public Zernio.V2.Api.ReviewsApi Reviews => _ReviewsApi ??= new Zernio.V2.Api.ReviewsApi(HttpClient, Configuration);

        private Zernio.V2.Api.SMSApi _SMSApi;

        public Zernio.V2.Api.SMSApi SMS => _SMSApi ??= new Zernio.V2.Api.SMSApi(HttpClient, Configuration);

        private Zernio.V2.Api.SupportApi _SupportApi;

        public Zernio.V2.Api.SupportApi Support => _SupportApi ??= new Zernio.V2.Api.SupportApi(HttpClient, Configuration);

        private Zernio.V2.Api.TeamApi _TeamApi;

        public Zernio.V2.Api.TeamApi Team => _TeamApi ??= new Zernio.V2.Api.TeamApi(HttpClient, Configuration);

        private Zernio.V2.Api.TrackingApi _TrackingApi;

        public Zernio.V2.Api.TrackingApi Tracking => _TrackingApi ??= new Zernio.V2.Api.TrackingApi(HttpClient, Configuration);

        private Zernio.V2.Api.UsageAndBillingApi _UsageAndBillingApi;

        public Zernio.V2.Api.UsageAndBillingApi UsageAndBilling => _UsageAndBillingApi ??= new Zernio.V2.Api.UsageAndBillingApi(HttpClient, Configuration);

        private Zernio.V2.Api.VerifyApi _VerifyApi;

        public Zernio.V2.Api.VerifyApi Verify => _VerifyApi ??= new Zernio.V2.Api.VerifyApi(HttpClient, Configuration);

        private Zernio.V2.Api.WebhooksApi _WebhooksApi;

        public Zernio.V2.Api.WebhooksApi Webhooks => _WebhooksApi ??= new Zernio.V2.Api.WebhooksApi(HttpClient, Configuration);

        private Zernio.V2.Api.WhatsAppApi _WhatsAppApi;

        public Zernio.V2.Api.WhatsAppApi WhatsApp => _WhatsAppApi ??= new Zernio.V2.Api.WhatsAppApi(HttpClient, Configuration);

        private Zernio.V2.Api.WorkspacesApi _WorkspacesApi;

        public Zernio.V2.Api.WorkspacesApi Workspaces => _WorkspacesApi ??= new Zernio.V2.Api.WorkspacesApi(HttpClient, Configuration);

        private Zernio.V2.Api.XApi _XApi;

        public Zernio.V2.Api.XApi X => _XApi ??= new Zernio.V2.Api.XApi(HttpClient, Configuration);

    }
}
