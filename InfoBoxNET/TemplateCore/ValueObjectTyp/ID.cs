//-----------------------------------------------------------------------
// <copyright file="ID.cs" company="Lifeprojects.de">
//     Class: ID
//     Copyright © Lifeprojects.de 2026
// </copyright>
//
// <author>2026 - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>16.06.2026</date>
//
// <summary>
// Domain Klasse zum Typ ID
// </summary>
//-----------------------------------------------------------------------

namespace System.Windows
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using InfoBoxNET.Core;

    public sealed class ID : ObjectValueBase
    {
        public ID(int id)
        {
            this.Value = id;
        }

        public ID(Guid id)
        {
            this.Value = id;
            this.ValueGuid = id;
        }

        public object Value { get; }

        public Guid ValueGuid { get; }

        public IDStatus Status { get; private set; }

        public static ID NewID()
        {
             return new ID(Guid.CreateVersion7()) { Status = IDStatus.New };
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return this.Value;
        }

        public override string ToString()
        {
            return this.Value.ToString();
        }

        public static implicit operator ID(Guid value)
        {
            ArgumentException.ThrowIfNullOrEmpty(value.ToString(), nameof(value));
            IDStatus state = IDStatus.None;

            if (value == Guid.Empty)
            {
                state = IDStatus.New;
            }
            else
            {
                state = IDStatus.Edit;
            }

            Guid outGuid = Guid.Empty;
            if (Guid.TryParse(value.ToString(), out outGuid) == false)
            {
                state = IDStatus.Error;
            }
            else
            {
                if (outGuid == Guid.Empty)
                {
                    outGuid = Guid.Empty;
                    state = IDStatus.New;
                }
                else
                {
                    state = IDStatus.Edit;
                }
            }

            ID instance = new ID((Guid)outGuid)
            {
                Status = state
            };

            return instance;
        }

        public static implicit operator ID(int value)
        {
            ArgumentException.ThrowIfNullOrEmpty(value.ToString(CultureInfo.CurrentCulture), nameof(value));
            IDStatus state = IDStatus.None;

            if (value < 1)
            {
                value = -1;
                state = IDStatus.New;
            }
            else
            {
                state = IDStatus.Edit;
            }

            ID instance = new ID(value)
            {
                Status = state
            };

            return instance;
        }

        public static implicit operator ID(long value)
        {
            ArgumentException.ThrowIfNullOrEmpty(value.ToString(CultureInfo.CurrentCulture), nameof(value));

            IDStatus state = IDStatus.None;

            if (value < 1)
            {
                value = -1;
                state = IDStatus.New;
            }
            else if (value > int.MaxValue)
            {
                state = IDStatus.Error;
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Wert ist größer als Int Max ({value})");
            }
            else
            {
                state = IDStatus.Edit;
            }

            ID instance = new ID((int)value)
            {
                Status = state
            };

            return instance;
        }

        public static implicit operator ID(decimal value)
        {
            ArgumentException.ThrowIfNullOrEmpty(value.ToString(CultureInfo.CurrentCulture), nameof(value));
            IDStatus state = IDStatus.None;

            if (value < 1)
            {
                value = -1;
                state = IDStatus.New;
            }
            else
            {
                state = IDStatus.Edit;
            }

            ID instance = new ID((int)value)
            {
                Status = state
            };

            return instance;
        }

        public static implicit operator ID(string value)
        {
            ArgumentException.ThrowIfNullOrEmpty(value.ToString(), nameof(value));
            IDStatus state = IDStatus.None;

            if (value == string.Empty)
            {
                state = IDStatus.New;
            }
            else
            {
                state = IDStatus.Edit;
            }

            int outString = -1;
            if (int.TryParse(value, out outString) == false)
            {
                state = IDStatus.Error;
            }
            else
            {
                if (outString < 1)
                {
                    outString = -1;
                    state = IDStatus.New;
                }
                else
                {
                    state = IDStatus.Edit;
                }
            }

            ID instance = new ID((int)outString)
            {
                Status = state
            };

            return instance;
        }

        public enum IDStatus
        {
            None = 0,
            New = 1,
            Edit = 2,
            Error = 3,
        }

    }
}
