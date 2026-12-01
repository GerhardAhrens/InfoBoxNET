namespace InfoBoxNET.Core
{
    using System.ComponentModel;

    public enum CommandButtons
    {
        [Description("Keine Auswahl")]
        None = 0,
        [Description("Anwendung beenden")]
        AppQuit = 1,
        [Description("Startseite")]
        Home = 2,
        [Description("Hilfe")]
        Help = 3,
        [Description("Zurück zur vorherigen Seite")]
        GoBack = 4,
        [Description("Passwort Verwaltung")]
        Passwords = 10,
        [Description("Import / Export Passwörter")]
        ImportExportPasswords = 11,
        [Description("Neuer Eintrag")]
        AddEntry = 12,
        [Description("Kopieren Eintrag")]
        CopyEntry = 13,
        [Description("Lösche Eintrag")]
        DeleteEntry = 14,
        [Description("Exportiere Passwörter")]
        ExportPasswords = 15,
        [Description("Liste drucken")]
        PrintDocument = 16,
        [Description("Historie für Einträge")]
        HistoryEntry = 17,
        [Description("Inventarverwaltung")]
        InventarOverview = 18,
        [Description("Informationen")]
        InformationPopup = 20,
        [Description("Einstellungen")]
        SettingsPopup = 21,
        [Description("Anmeldung")]
        Login = 22,
        [Description("Katalog Passwortgruppe")]
        CatPasswordGroup = 30,
        [Description("Katalog Inventartypen")]
        CatInventoryTypes = 31,
        [Description("Katalog Schlagworte")]
        CatKeywords = 32,
        [Description("Katalog Verkäufer")]
        CatVerkaefer = 33,
    }
}
