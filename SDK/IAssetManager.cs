using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Nox.AssetBundles {
	/// <summary>
	/// Interface for managing assets,
	/// providing methods for loading assets both asynchronously and synchronously.
	/// </summary>
	public interface IAssetManager {
		/// <summary>
		/// Asynchronously loads an asset from the specified path.
		/// </summary>
		/// <param name="path"></param>
		/// <param name="by"></param>
		/// <param name="progress"></param>
		/// <param name="cancellationToken">Stops the read of the bundle.</param>
		/// <returns></returns>
		public UniTask<IAsset> LoadFileAsync(
			string path,
			string by,
			IProgress<float> progress = null,
			CancellationToken cancellationToken = default
		);

		/// <summary>
		/// Unloads the asset at the specified path.
		/// </summary>
		/// <param name="path"></param>
		/// <param name="by"></param>
		void DetachFile(string path, string by);

		/// <summary>
		/// Attaches an existing AssetBundle to the manager.
		/// </summary>
		/// <param name="ab"></param>
		/// <param name="path"></param>
		/// <param name="by"></param>
		/// <returns></returns>
		IAsset AttachFile(AssetBundle ab, string path, string by);
	}
}
