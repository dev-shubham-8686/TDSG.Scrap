namespace TDSGScrapManagement.Model.Common
{
    public class CommonStatus
    {
    }

    public enum FormType
    {
        ScrapManagement = 1
    }

    public enum ApprovalTaskStatus
    {
        Draft = 1,
        Save = 2,
        InReview = 3,
        Rejected = 4,
        Cancelled = 5,
        UnderAmendment = 6,
        Completed = 7,
        PullBack = 8,
        Pending = 9,
        Closed = 10,
        Revised = 11,
        Skipped = 12,
        Reminder = 13,
        Approved = 14,
        AutoApproved = 15,
        ReSubmitted = 16,
        InProcess = 17,
        UnderReview = 18,
        Reject = 19,
        Allow = 20,
        Decline = 21,
        Reviewed = 22,
        Submitted = 23,
        ReviewDeclined = 24,
        UnderApproval = 25,
        ReOpen = 26,
        W1Completed = 27,
        ToshibaTechnicalReview = 28,
        UnderToshibaApproval = 29,
        LogicalAmendment = 30,
        PCRNPending = 31,
        UnderImplementation = 32,
        ResultMonitoring = 33,
        LogicalAmendmentInReview = 34
    }

    public enum EmailNotificationAction
    {
        Submitted = 1,
        ReSubmitted = 2,
        Approved = 3,
        Rejected = 4,
        Closed = 5,
        Amended = 6,
        Completed = 7,
        PullBack = 8,
        FinalSubmitted = 9,
        delegateUser = 10,
        Created = 11,
        ParallelSubmit = 12,
        Reminder = 13,
        JudgmentTrialNo = 14,
        Information = 15,
        AutoApproved = 16,
        Reopen = 17,
        ApproveInformed = 18,
        NotifyManager = 19,
        NotifyWokrDone = 20,
        NotifyReviewManager = 21,
        Allow = 22,
        Decline = 23,
        AllowBoth = 24,
        LogicalAmend = 25,
        W1Completed = 26,
        UnderImplementation = 27,
        ResultMonitoring = 28,
        ResultSubmit = 29,
        ResultApprove = 30,
        ResultReject = 31,
        ToshibaTeamDiscussion = 32,
        ToshibaTeamApproval = 33,
        PcrnRequired = 34,
        AdvisorData = 35,
        SubmitAdvsior = 36,
        RingiGenerate = 37,
        SerialNumberValidated = 38
    }

    public enum HistoryAction
    {
        Submit = 1,
        ReSubmitted = 2,
        Approved = 3,
        Rejected = 4,
        Cancelled = 5,
        AskToAmend = 6,
        Completed = 7,
        Closed = 8,
        PullBack = 9,
        Draft = 10,
        InReview = 11,
        Copy = 12,
        Save = 13,
        UnderAmendment = 14,
        Revise = 15,
        SendToManager = 16,
        NotifyMembers = 17,
        ReviewByManager = 18,
        Allow = 19,
        Decline = 20,
        LogicalAmendment = 21,
        Update = 22,
        ToshibaApproved = 23,
        ToshibaApprovalRequired = 24,
        PCRNRequired = 25,
        ToshibaDiscussionRequired = 26,
        UpdateTargetDate = 27,
        Reject = 28,
        AdvisorUpdate = 29,
        AutoApproved = 30,
        PCRNNotRequired = 31,
        Delegate = 32
    }

    public enum ApprovalStatus
    {
        Approved = 1,
        Rejected = 2,
        AskToAmend = 3,
        LogicalAmendment = 4,
        Comment = 5
    }

    public enum ValidationStatus
    {
        Validated = 1,
        ValidationFailed = 2,
        ValidationInProgress = 3,
    }
}
