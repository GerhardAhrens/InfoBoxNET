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

        /* Passwortverwaltung */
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
        [Description("Passwortliste drucken")]
        PrintDocument = 16,
        [Description("Historie für Einträge")]
        HistoryEntry = 17,

        /* Inventarverwaltung */
        [Description("Inventarverwaltung")]
        InventarOverview = 18,
        [Description("Inventar exportieren")]
        ExportInventar = 19,
        [Description("Inventar drucken")]
        PrintInventarDocument = 20,
        [Description("Import / Export Inventar")]
        ImportExportInventar = 21,
        [Description("Anzeigen Inverntarbild")]
        ShowInventarImage = 22,
        [Description("Anzeigen Kaufbeleg")]
        ShowPaymentImage = 23,

        /* Kontaktverwaltung */
        [Description("Kontaktverwaltung")]
        KontaktOverview = 24,

        [Description("Kontakte exportieren")]
        ExportKontakt = 25,

        [Description("Kontakte drucken")]
        PrintKontaktDocument = 26,

        [Description("Import / Export Kontakte")]
        ImportExportKontakte = 27,

        /* Dokumentenverwaltung */
        DokumentOverview = 30,

        /* Kataloge / Stammdaten */
        [Description("Katalog Passwortgruppe")]
        CatPasswordGroup = 50,
        [Description("Katalog Inventartypen")]
        CatInventoryTypes = 51,
        [Description("Katalog Schlagworte")]
        CatKeywords = 52,
        [Description("Katalog Verkäufer")]
        CatVerkaefer = 53,
        [Description("Katalog Kontakttypen")]
        CatKontaktTyp = 54,
        [Description("Katalog Dokumenttypen")]
        CatDokumentTyp = 55,
        [Description("Informationen")]
        InformationPopup = 100,
        [Description("Einstellungen")]
        SettingsPopup = 101,
        [Description("Anmeldung")]
        Login = 102,
    }
}
