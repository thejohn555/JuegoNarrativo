using System;
using System.Collections.Generic;

namespace Audio.Enums
{
    #region EditorEnums

    public enum SoundOptions
    {
        Sequentially,
        Random,
        Single
    }

    public enum VarOptions
    {
        Float,
        Int,
        Bool,
        Enum
    }

    #endregion EditorEnums

    #region ID

    public enum SFXID
    {
        NULL,
        Dialogue,
        Object,
        TabernAmbience,
        TabernAmbience2
    }

    public enum MusicID
    {
        NULL,
        Tabern,
        MainMenu,
        Sequence
    }

    public enum AudioEventsID
    {
        NULL,
        TabernAmbienceEvent,
        Footsteps,
        Dialogue
    }

    public enum AudioBankID
    {
        NULL,
        StepsBank,
        ItemBank
    }

    #endregion ID
}