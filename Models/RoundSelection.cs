using System.ComponentModel.DataAnnotations;
namespace AdmissionForm.Models
{
    public class RoundSelection
    {
        [Key]
        public int ID { get; set; }
        public static readonly string[,] GENDER_CHOICES = {
            { "Male", "Male" },
            { "Female", "Female" }
        };

        public static readonly string[,] ROUND_CHOICES = {
            { "1", "1" },
            { "2", "2" },
            { "3", "3" },
            { "SPECIAL RESERVATION", "SPECIAL RESERVATION" },
            { "SUPPLEMENTARY", "SUPPLEMENTARY" }
        };

        public static readonly string[,] BRANCH_CHOICES = {
            { "B.TECH AD", "AD-ARTIFICIAL INTELLIGENCE AND DATA SCIENCE" },
            { "B.E CIVIL", "CE-CIVIL ENGINEERING" },
            { "B.TECH CSBS", "CB-COMPUTER SCIENCE AND BUSINESS SYSTEM" },
            { "B.E CSE", "CS-COMPUTER SCIENCE AND ENGINEERING" },
            { "B.E EEE", "EE-ELECTRICAL AND ELECTRONICS ENGINEERING" },
            { "B.E ECE", "EC-ELECTRONICS AND COMMUNICATION ENGINEERING" },
            { "B.TECH IT", "IT-INFORMATION TECHNOLOGY" },
            { "B.E MECH", "ME-MECHANICAL ENGINEERING" }
        };

        public static readonly string[,] QUOTA_CHOICES = {
            { "ACADEMIC GENERAL", "ACADEMIC GENERAL" },
            { "VOCATIONAL GENERAL", "VOCATIONAL GENERAL" },
            { "7.5% GOVT GENERAL", "7.5% GOVT GENERAL" },
            { "7.5% GOVT VOCATIONAL", "7.5% GOVT VOCATIONAL" },
            { "SPORTS QUOTA", "SPORTS QUOTA" },
            { "EX-SERVICE MAN QUOTA", "EX-SERVICE MAN QUOTA" },
            { "DIFFERENTLY ABLED PERSON QUOTA", "DIFFERENTLY ABLED PERSON QUOTA" }
        };

        public string Round { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string QuotaType { get; set; } = string.Empty;
        public string Upward { get; set; } = string.Empty;
        public DateTime TneaDate { get; set; }
        public int Year { get; set; }
        public int OC { get; set; } = 0;
        public int BC { get; set; } = 0;
        public int MBC { get; set; } = 0;
        public int BCM { get; set; } = 0;
        public int SC { get; set; } = 0;
        public int ST { get; set; } = 0;
        public int SCA { get; set; } = 0;
        public string Gender { get; set; } = string.Empty;
    }
}