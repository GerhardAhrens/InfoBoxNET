//-----------------------------------------------------------------------
// <copyright file="ViewColumnAttribute .cs" company="Lifeprojects.de">
//     Class: ViewColumnAttribute
//     Copyright © Gerhard Ahrens, 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>development@lifeprojects.de</email>
// <date>04.12.2026</date>
//
// <summary>Class for ViewColumnAttribute</summary>
//-----------------------------------------------------------------------

namespace System.Data.SQLite
{
    using System;

    [AttributeUsage(AttributeTargets.Property)]
    public class ViewColumnAttribute : Attribute
    {
        public ViewColumnAttribute(string source, string alias = null)
        {
            this.Source = source;
            this.Alias = alias;
        }

        public string Source { get; }
        public string Alias { get; }
    }
}
