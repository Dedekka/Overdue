using System;
using System.Collections.Generic;
using UnityEditor.Sprites;
using UnityEngine;

public class AtlasCoverParser : IGoogleParser
{
    private readonly MainGoogleSettings _mainGoogleSettings;
    private CoverAtlasSettings _currentGenreSettings;
    
    public AtlasCoverParser(MainGoogleSettings mainGoogleSettings)
    {
        _mainGoogleSettings = mainGoogleSettings;
        _mainGoogleSettings.AtlasSettings = new List<CoverAtlasSettings>();
    }

    public void Parse(string headerName, string token)
    {
        switch (headerName)
        {
            case "ID":
                int id = Convert.ToInt32(token);
                Debug.Log($"AtlasCoverParser, Id:{id}");

                _currentGenreSettings = new CoverAtlasSettings()
                {
                    ID = id,
                    TypeAtlas = (TypeCoverAtlas)id
                };
                _mainGoogleSettings.AtlasSettings.Add(_currentGenreSettings);
                break;
            case "Atlas":
                break;
            case "Path":
                _currentGenreSettings.Path = token;
                break;
            case "Description":
                _currentGenreSettings.Description = token;
                break;
            default:
                throw new Exception($"Invalid header: {headerName}");
        }
    }
}