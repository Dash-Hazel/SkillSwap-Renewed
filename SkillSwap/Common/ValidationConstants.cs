namespace SkillSwap.Common
{
    public class ValidationConstants
    {
        //User
        public const int FirstNameMinLength = 2;
        public const int FirstNameMaxLength = 45;
        public const int SecondNameMinLength = 2;
        public const int SecondNameMaxLength = 45;

        public const int EmailMinLength = 10;
        public const int EmailMaxLength = 60;

        public const int PhoneNumberMinLength = 10;
        public const int PhoneNumberMaxLength = 12;

        

        //Skill
        public const int NameMinLength = 5;
        public const int NameMaxLength = 20;

        public const int SkillDescriptionMinLength = 10;
        public const int SkillDescriptionMaxLength = 300;

        

        //Request
        public const int TitleMinLength = 2;
        public const int TitleMaxLength = 40;

        public const int RequestDescriptionMinLength = 10;
        public const int RequestDescriptionMaxLength = 300;


    }
}
