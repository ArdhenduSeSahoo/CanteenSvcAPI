namespace CanteenSvcAPI.Utility
{
    public class CustomDataConstants
    {
        public static readonly int MaxCartItemCount = 2;
        public static int BreakfastTimeHour = 8;
        public static int LunchTimeHour = 11;
        public static int SnacksTimeHour = 16;
        public static int DinnerTimeHour = 17;

        public static int BreakfastTimeHourEnd = 11;
        public static int LunchTimeHourEnd = 15;
        public static int SnacksTimeHourEnd = 19;
        public static int DinnerTimeHourEnd = 20;

        public static string ProjectFolder = Path.Combine(Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "CMS_Files");
        public static string ProductionProjectFolder = "CMS_Files";
        public static string CustomViewPath = "CustomView";

        public static string jwtTokencookieName = "iqweurhdsakfhabvdsreteh";
        public static string DefaultSecret = "asdwieurqwuerlkmcnzxmnvafjkasjdflkajs";
        public static string RoleAdmin = "Admin";
        public static string RoleCommitteeMemberOrEmployee = "CommitteeMember,Employee";
        public static string RoleCommitteeMember = "CommitteeMember";
        public static string RoleCanteenEmployee = "CanteenEmployee";
        public static string RoleEmployee = "Employee";
        public static int RoleCommitteeMemberInt = 4;
        public static int RoleCanteenEmployeeInt = 2;
        public static int RoleEmployeeInt = 3;
        public static string PortalAuthValidater = "PortalAuthValidater";
    }

}
