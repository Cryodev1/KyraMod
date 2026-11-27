using MiraAPI.Utilities.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace KyraMod.Assets;

public static class KyraAssets
{
    private const string _path = "KyraMod.Resources";

    public static LoadableAsset<Sprite> GreenIcon { get; } = new LoadableResourceAsset($"{_path}.Green.png", 100);
}
