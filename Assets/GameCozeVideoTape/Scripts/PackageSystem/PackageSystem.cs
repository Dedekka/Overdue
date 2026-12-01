using System.Collections.Generic;
using UnityEngine;

public class PackageSystem : MonoBehaviour
{
    [SerializeField] private Transform _returnedPresentPosition;
    [SerializeField] private List<PackageSlot> _packageSlot;

    // У тебя есть список слотов 

    public void SetPackage(Present currentPresent)
    {
        if (CheckFreeSlot(out PackageSlot packageSlot))
        {
            if (packageSlot.CheckSlot())
            {
                SetSlot(packageSlot, currentPresent);
            }
        }
        else
        {
            currentPresent.transform.position = _returnedPresentPosition.position;
            currentPresent.transform.rotation = _returnedPresentPosition.rotation;
            currentPresent.Drop();
        }

        //for (int i = 0; i < _packageSlot.Count; i++)
        //{
        //    PackageSlot slot = _packageSlot[i];
        //    // Проверяем занят ли этот слот подарком
        //    Debug.Log($"PackageSystem, ID:{i}, Free:{slot.CheckSlot()}");
        //    if (slot.CheckSlot())
        //    {
        //        SetSlot(slot, currentPresent);
        //        break;
        //    }
        //}
    }

    public bool CheckFreeSlot(out PackageSlot packageSlot)
    {
        packageSlot = null;
        bool freeSlot = false;
        for (int i = 0; i < _packageSlot.Count; i++)
        {
            PackageSlot slot = _packageSlot[i];
            // Проверяем занят ли этот слот подарком
            Debug.Log($"PackageSystem, ID:{i}, Free:{slot.CheckSlot()}");
            if (slot.CheckSlot())
            {
                packageSlot = slot;
                freeSlot = true;
                break;
            }
        }
        return freeSlot;
    }

    private void SetSlot(PackageSlot slot, Present currentPresent)
    {
        slot.SetSlot(currentPresent);
        // Устанавливаем наш подарок
        // 
    }



}
