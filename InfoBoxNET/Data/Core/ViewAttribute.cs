//-----------------------------------------------------------------------
// <copyright file="ViewAttribute .cs" company="Lifeprojects.de">
//     Class: ViewAttribute
//     Copyright © Gerhard Ahrens, 2026
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>development@lifeprojects.de</email>
// <date>04.12.2026</date>
//
// <summary>Class for ViewAttribute</summary>
//-----------------------------------------------------------------------

namespace System.Data.SQLite
{
    using System;

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ViewAttribute : Attribute
    {
        public ViewAttribute(string name)
        {
            this.Name = name;
        }

        public string Name { get; }
    }
}
