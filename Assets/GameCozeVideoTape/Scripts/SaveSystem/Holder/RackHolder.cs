using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RackHolder
{
    [field: SerializeField] public SaveRack SaveRack { get; private set; }
    public List<RackData> LoadedRack;
    public int IdTvSlot;
    public event Action OnUpdateItems;
    public event Action OnSave;

    public void AddRack(Dictionary<int, RackGenre> racksDictionary,int id)
    {
        GetCassetteItems(racksDictionary, out List<RackData> items);
        if (SaveRack == null)
        {
            SaveRack = new SaveRack(id, items.ToArray());
        }
        else
        {
            SaveRack.SetSave(id, items.ToArray());
        }
    }

    public void SetUpdate(Dictionary<int, CassetteObject> _cassetsDictionary, Dictionary<int, RackGenre> racksDictionary, TV tV)
    {
        RackGenre tempRack;
        SaveSubGange[] SubGangeData;
        for (int i = 0; i < LoadedRack.Count; i++)
        {
            if (racksDictionary.TryGetValue(LoadedRack[i].IdGange, out tempRack))
            {
                SubGangeData = LoadedRack[i].SubGangeData;
                ChangeDataShelf(tempRack.SubGenreShelfs, _cassetsDictionary, SubGangeData);
            }
        }

        if (CheckIdCassette(IdTvSlot))
        {
            if (_cassetsDictionary.TryGetValue(IdTvSlot, out CassetteObject Cassette))
            {
                tV.OnLoadTv(Cassette);
            }
        }
    }

    public void UpdateItems()
    {
        LoadedRack = SaveRack.Items;
        IdTvSlot = SaveRack.IdTvSlot;
        OnUpdateItems?.Invoke();
    }

    public void Save()
    {
        OnSave?.Invoke();
    }

    private void GetCassetteItems(Dictionary<int, RackGenre> racksDictionary, out List<RackData> rackData)
    {
        rackData = new List<RackData>();
        RackGenre tempRack;
        for (int i = 1; i < (int)Genre.End; i++)
        {
            if (racksDictionary.TryGetValue(i, out tempRack))
            {
                if (CheckShelf(tempRack, out RackData rack))
                {
                    rackData.Add(rack);
                }
            }
        }
    }

    private void ChangeDataShelf(List<DataShelf> dataShelf, Dictionary<int, CassetteObject> _cassetsDictionary, SaveSubGange[] SubGangeData)
    {
        SubGenreShelf shelf = null;
        SaveSubGange saveSubGange;

        for (int i = 0; i < SubGangeData.Length; i++)
        {
            saveSubGange = SubGangeData[i];
            shelf = dataShelf.Find((x) => x.SubGenreindex == saveSubGange.IdSubGange).SubGenreShelfs;

            if (shelf == null)
            {
                Debug.LogError("ChangeDataShelf Not Found shelf");
                return;
            }
            ChangeShelfSlot(shelf.ShelfSlot.ToList(), _cassetsDictionary, saveSubGange.Slots);
        }
    }

    private void ChangeShelfSlot(List<BazeSlot> ShelfSlot, Dictionary<int, CassetteObject> _cassetsDictionary, SaveSlot[] SubGangeData)
    {
        CassetteObject tempCassette;
        BazeSlot bazeSlot = null;
        SaveSlot saveSlot;
        for (int i = 0; i < SubGangeData.Length; i++)
        {
            saveSlot = SubGangeData[i];
            bazeSlot = ShelfSlot.Find((x) => x.IdSlot == saveSlot.IdSlot);

            if (bazeSlot == null)
            {
                Debug.LogError("ChangeDataShelf Not Found shelf");
                return;
            }
            if (_cassetsDictionary.TryGetValue(saveSlot.IdCassette, out tempCassette))
            {
                bazeSlot.Load(tempCassette);
            }
            else
            {
                Debug.LogError("ChangeShelfSlot Not Found CassetteObject");
                return;
            }
        }
    }

    private bool CheckShelf(RackGenre rackGenre, out RackData rackData)
    {
        List<SaveSubGange> saveSub = new List<SaveSubGange>();
        rackData = null;
        bool isInstall = false;
        DataShelf dataShelf;
        for (int i = 0; i < rackGenre.SubGenreShelfs.Count; i++)
        {
            dataShelf = rackGenre.SubGenreShelfs[i];

            if (CheckSlot(dataShelf, out SaveSubGange saveSubGange))
            {
                isInstall = true;
                saveSub.Add(saveSubGange);
            }
        }

        if (isInstall)
        {
            rackData = new RackData()
            {
                IdGange = rackGenre.Id,
                SubGangeData = saveSub.ToArray()
            };
        }

        return isInstall;
    }

    private bool CheckSlot(DataShelf dataShelf, out SaveSubGange saveSubGange)
    {
        saveSubGange = new SaveSubGange();
        List<SaveSlot> Slots = new List<SaveSlot>();
        bool isInstall = false;
        BazeSlot[] ShelfSlot = dataShelf.SubGenreShelfs.ShelfSlot;
        BazeSlot slot;
        for (int i = 0; i < ShelfSlot.Length; i++)
        {
            slot = ShelfSlot[i];
            if (!slot.IsEmpty)
            {
                isInstall = true;
                Slots.Add(new SaveSlot()
                {
                    IdSlot = slot.IdSlot,
                    IdCassette = slot.IdInstallCassette,
                });
                Debug.Log($"CheckSlot, IdSlot:{slot.IdSlot}, IdCassette:{slot.IdInstallCassette}");
            }
        }

        if (isInstall)
        {
            saveSubGange.IdSubGange = dataShelf.SubGenreindex;
            saveSubGange.Slots = Slots.ToArray();
        }
        return isInstall;
    }

    private bool CheckIdCassette(int id)
    {
        return id > 0;
    }
}