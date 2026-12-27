using NUnit.Framework;
using SaveLoadSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

[Serializable]
public class ItemSettings 
{
    public string Original_Title;
    public int Id;
    public int IdGenre;
    public int IdSubGenre;
    public TypeCoverAtlas Atlas;
    public int MaterialIndex;
    public int StikerIndex;
}

[Serializable]
public class ItemLanguage
{
    public string Original_Title;
    public int Id;
    public string En;
    public string Ru;

    public string GetLanguage(Language language)
    {
        string currentLanguage = language switch
        {
            Language.en => En,
            Language.ru => Ru,
            _ => throw new NotImplementedException()
        };
        return currentLanguage;
    }
}

[Serializable]
public class GenreSettings
{
    public string GenreName;
    public int IdGenre;
    public int MaterialIndex;
    public string Audio;
    //public GenreVideo GenreVideo;
    public List<SubGenreSettings> SubGenreList;
}

[Serializable]
public class GenreLanguage
{
    public string GenreName;
    public int IdGenre;
    public VideoClip En_Video;
    public VideoClip Rus_Video;

    public VideoClip GetLanguage(Language language)
    {
        VideoClip currentLanguage = language switch
        {
            Language.en => En_Video,
            Language.ru => Rus_Video,
            _ => throw new NotImplementedException()
        };
        return currentLanguage;
    }
}

[Serializable]
public class SubGenreSettings
{
    public string SubGenreName;
    public int IdSubGenre;
    public int MaterialIndex;
}

[Serializable]
public class GenreVideo
{
    public VideoClip Video;
    public string Audio;
    public int IdGenre;

    public void Set(int idGenre,VideoClip videoClip, string audio)
    {
        Video = videoClip;
        Audio = audio;
        IdGenre = idGenre;
    }
}

[Serializable]
public class CoverAtlasSettings
{
    public string Description;
    public int ID;
    public TypeCoverAtlas TypeAtlas;
    public string Path;
}

    [Serializable]
public enum TypeCoverAtlas
{
    Cover_1 = 1,
    Cover_2,
    Cover_3,
    Cover_4,
    Cover_5,
    Cover_6
}