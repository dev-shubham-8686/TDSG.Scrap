using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Common
{
    public static class MovementType
    {
        public const string RegularScrap = "Regular Scrap";
        public const string TrialScrap = "Trial Scrap";
        public const string Recoverable = "Recoverable";
        public const string AssetPosting = "Asset (CWIP) Posting";
    }

    public static class MaterialType
    {
        public const string RM = "RM";
        public const string FG = "FG";
        public const string SFG = "SFG";
        public const string FOCRM = "FOC RM";
    }
}
