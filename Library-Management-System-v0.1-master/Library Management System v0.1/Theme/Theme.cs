namespace Library_Management_System_v0._1.Theme
{
    /// <summary>Shared colors and font fallbacks for every screen and reusable visual component.</summary>
    internal static class Theme
    {
        public static readonly Color Maroon = ColorTranslator.FromHtml("#800020");
        public static readonly Color MaroonHover = ColorTranslator.FromHtml("#A01438");
        public static readonly Color MaroonDeep = ColorTranslator.FromHtml("#4A0016");
        public static readonly Color Cream = ColorTranslator.FromHtml("#F3E6D5");
        public static readonly Color Panel = ColorTranslator.FromHtml("#F3E6D5");
        public static readonly Color Border = ColorTranslator.FromHtml("#E3CBB8");
        public static readonly Color BorderHover = ColorTranslator.FromHtml("#D3B29C");
        public static readonly Color Ink = ColorTranslator.FromHtml("#2B0B14");
        public static readonly Color Muted = ColorTranslator.FromHtml("#7D5560");
        public static readonly Color Placeholder = ColorTranslator.FromHtml("#7D5560");
        public static readonly Color Danger = ColorTranslator.FromHtml("#B3261E");
        public static readonly Color DangerHover = ColorTranslator.FromHtml("#951D16");
        public static readonly Color RowHover = ColorTranslator.FromHtml("#FFF3EA");
        public static readonly Color RowSelected = ColorTranslator.FromHtml("#F9E3E8");
        public static readonly Color RowLine = ColorTranslator.FromHtml("#F0E2D5");

        public static readonly Color Primary = Maroon;
        public static readonly Color Secondary = Cream;
        public static readonly Color Background = ColorTranslator.FromHtml("#FFF9F2");
        public static readonly Color Accent = ColorTranslator.FromHtml("#D45060");
        public const int PageHeadingPoints = 26, SectionHeadingPoints = 17, CardHeadingPoints = 13;
        public const int BodyPoints = 10, CaptionPoints = 9, KpiPoints = 24;
        public const int ButtonHeight = 42, InputHeight = 44, ButtonRadius = 10, InputRadius = 9, CardRadius = 12;
        public const int SpaceXS = 4, SpaceSM = 8, SpaceMD = 12, SpaceLG = 16, SpaceXL = 24, SpaceXXL = 32;
        // Compatibility aliases used by the other existing forms and controls.
        public static readonly Color Line = Border;
        public static readonly Color Error = Danger;
        public static readonly Color Available = ColorTranslator.FromHtml("#2E7D4F");
        public static readonly Color HoverRow = RowHover;
        public static readonly Color SelectedRow = RowSelected;
        public static readonly Color Separator = RowLine;
        public static readonly Color InputHover = ColorTranslator.FromHtml("#D3B29C");
        public static readonly Color DueSoonText = ColorTranslator.FromHtml("#8A5A00");
        public static readonly Color DueSoonFill = ColorTranslator.FromHtml("#FFF0D6");
        public static readonly Color OverdueFill = ColorTranslator.FromHtml("#FBE3E1");
        public static readonly Color OnTimeFill = ColorTranslator.FromHtml("#E3F2E8");

        private static readonly string _headingFamily = "Georgia";
        private static readonly string _bodyFamily = "Segoe UI";

        public static Font HeadingFont(float points, FontStyle style = FontStyle.Bold) =>
            new Font(_headingFamily, points, style, GraphicsUnit.Point);

        public static Font BodyFont(float points, FontStyle style = FontStyle.Regular) =>
            new Font(_bodyFamily, points, style, GraphicsUnit.Point);

    }
}

