using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface
{
    public interface IZarizeni
    {
        bool JeZapnuto { get; }
        
        void Zapni();
        
        void Vypni();
    }
}
