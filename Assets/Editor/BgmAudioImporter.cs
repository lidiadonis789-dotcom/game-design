using System;
using UnityEditor;
using UnityEngine;

namespace CountyMystery.Editor
{
    public sealed class BgmAudioImporter : AssetPostprocessor
    {
        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Audio/Bgm/", StringComparison.Ordinal)) return;
            var importer = (AudioImporter)assetImporter;
            importer.forceToMono = false;
            importer.loadInBackground = true;
            var settings = new AudioImporterSampleSettings
            {
                loadType = AudioClipLoadType.Streaming,
                compressionFormat = AudioCompressionFormat.Vorbis,
                quality = .75f,
                sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate
            };
#if UNITY_6000_0_OR_NEWER
            settings.preloadAudioData = false;
#else
            importer.preloadAudioData = false;
#endif
            importer.defaultSampleSettings = settings;
        }
    }
}
