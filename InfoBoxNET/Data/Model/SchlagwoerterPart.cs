//-----------------------------------------------------------------------
// <copyright file="SchlagwoerterPart.cs" company="Lifeprojects.de">
//     Class: SchlagwoerterPart
//     Copyright © Lifeprojects.de 2025
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>Gerhard Ahrens@Lifeprojects.de</email>
// <date>28.06.2025 14:24</date>
//
// <summary>
// Klasse für 
// </summary>
//-----------------------------------------------------------------------

namespace InfoBoxNET.Model
{
    using System.Data.SQLite;
    using System.Text.Json.Serialization;

    public sealed partial class Schlagwoerter
    {
        [JsonIgnore]
        public string FullName
        {
            get
            {
                return $"{this.Title}-{this.Rubrik}-{this.IsAktiv}";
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
