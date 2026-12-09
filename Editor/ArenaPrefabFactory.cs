using System.IO;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGFramework.Battle.Editor
{
    /// <summary>A new arena for the arena database's list: an empty prefab, named for the arena, made in a preview scene so the open one is untouched.</summary>
    internal sealed class ArenaPrefabFactory : IListedAssetFactory
    {
        private const string FOLDER    = "Assets/RPG Framework/Arenas";
        private const string EXTENSION = ".prefab";
        private const string NEW_NAME  = "NewArena";

        private const string KIND      = "Arena";

        private readonly string[] m_Kinds;

        internal ArenaPrefabFactory()
        {
            m_Kinds = new[] { KIND };
        }

        string[] IListedAssetFactory.Kinds => m_Kinds;

        string IListedAssetFactory.Folder => FOLDER;

        string IListedAssetFactory.Extension(int kind) => EXTENSION;

        string IListedAssetFactory.NewName(int kind) => NEW_NAME;

        Object IListedAssetFactory.Create(int kind, string path)
        {
            Scene      scene  = EditorSceneManager.NewPreviewScene();
            GameObject arena  = new GameObject(Path.GetFileNameWithoutExtension(path));
            GameObject prefab;

            try
            {
                SceneManager.MoveGameObjectToScene(arena, scene);

                prefab = PrefabUtility.SaveAsPrefabAsset(arena, path);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }

            return prefab;
        }
    }
}
