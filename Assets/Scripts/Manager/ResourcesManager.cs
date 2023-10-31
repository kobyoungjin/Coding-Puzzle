using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Robot.Singleton
{
    public class ResourcesManager : Singleton<ResourcesManager>
    {
        public Dictionary<string, Sprite> sprites { get; private set; }
        public Dictionary<string, GameObject> prefabs { get; private set; }
        public Dictionary<string, AnimationClip> animationClips { get; private set; }
		
		// Objects & Tiles (Entity Sync Mechanism)
        public Dictionary<string, Texture> textures { get; private set; }
        public Dictionary<string, GameObject> entities { get; private set; }
        public Dictionary<string, GameObject> createdPrefabs { get; private set; }

        public void initResourcesManager()
        {
            sprites = new Dictionary<string, Sprite>();
            prefabs = new Dictionary<string, GameObject>();
            animationClips = new Dictionary<string, AnimationClip>();
            setDictionary<Sprite>(sprites, "Images");
            setDictionary<GameObject>(prefabs, "Prefabs");
            setDictionary<AnimationClip>(animationClips, "Animations");
			
            textures = new Dictionary<string, Texture>();
            entities = new Dictionary<string, GameObject>();
            createdPrefabs = new Dictionary<string, GameObject>();
            setDictionary<Texture>(textures, "Entity");
            setDictionary<GameObject>(entities, "Entity");
        }

        private void setDictionary<T>(Dictionary<string, T> dictionary,string path) where T : Object
        {
            foreach (var sprite in Resources.LoadAll<T>(path) as T[])
            {
                dictionary[sprite.name] = sprite;
            }

        }

        public IEnumerable<T> getValues<T>(Dictionary<string, T> dictionary, string contains, string trim = null) where T : Object
        {
            return from prefab in dictionary.Values where  prefab.name.Contains(contains) && (trim == null || !prefab.name.Contains(trim) ) select prefab;
        }        
    }
   
} // namespace Robot.Singleton