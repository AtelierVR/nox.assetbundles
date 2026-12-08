using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Nox.AssetBundles;
using UnityEngine;
namespace Nox.CCK.AssetBundles {
	public static class GlobalAssetBundleManager {
		public static IAssetManager manager;

		public static UniTask<IAsset> LoadFileAsync(
			string path,
			string by,
			IProgress<float> progress = null,
			CancellationToken cancellationToken = default
		) => manager.LoadFileAsync(path, by, progress, cancellationToken);

		public static void DetachFile(string path, string by)
			=> manager.DetachFile(path, by);

		public static IAsset AttachFile(AssetBundle ab, string path, string by)
			=> manager.AttachFile(ab, path, by);

		/// <summary>
		/// Unloads and forgets every bundle the current manager kept loaded (a player build unloads them
		/// underneath us: reusing one afterwards kills the editor).
		/// </summary>
		public static void Reset() {
			if (manager is AssetManager concrete)
				concrete.UnloadAll();
		}
	}
}
