using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    [Serializable]
    public enum Operation
    {
        Login, End,
        GetAllPosetioci,GetAllKustosi,
        GetAllEvidencije, GetAllPostavke,
        UcitajEvidencijeSaZahtevom,
        PretraziKustosa,
        PretraziPosetioca,
        PretraziEvidenciju,
        PretraziPostavku,
        PromeniEvidenciju,
        KreirajEvidenciju,

        //posetioci sk
        GetAllKategorije,
        UcitajSpecificPosetioce,
        PromeniPosetioca,
        ObrisiPosetioca,
        KreirajPosetioca,
        UbaciKategoriju,
    }
}
