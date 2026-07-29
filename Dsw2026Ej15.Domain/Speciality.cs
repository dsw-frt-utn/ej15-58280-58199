using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej15.Domain
{
    public class Speciality : BaseEntity
    {
        public string name {  get; set; }
        public string description { get; set; }
        public Speciality () { }
    }
}
