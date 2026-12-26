//-----------------------------------------------------------------------
// <copyright file="KontaktPart.cs" company="www.lifeprojects.de">
//     Class: Kontakt
//     Copyright © www.lifeprojects.de 2026
// </copyright>
//
// <author>Gerhard Ahrens - www.lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>22.12.2026</date>
//
// <summary>
// Klasse für Kontakt
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.Model
{
    using System.Data.SQLite;
    using System.Text.Json.Serialization;

    public partial class Kontakte
    {
        [JsonIgnore]
        public string FullName
        {
            get
            {
                return $"{this.Id}|{this.Vorname}|{this.Nachname1}";
            }
        }

        [JsonIgnore]
        public string Timestamp
        {
            get
            {
                string result = string.Empty;

                TimeStamp ts = new TimeStamp();
                result = ts.MaxEntry(this.CreatedOn, this.CreatedBy, this.ModifiedOn, this.ModifiedBy);

                return result;
            }
        }
    }
}
