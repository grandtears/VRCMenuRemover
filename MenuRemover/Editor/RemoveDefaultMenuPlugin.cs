using System.Linq;
using nadena.dev.ndmf;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;
using MenuRemover;

[assembly: ExportsPlugin(typeof(MenuRemover.Editor.RemoveDefaultMenuPlugin))]

namespace MenuRemover.Editor
{
    public class RemoveDefaultMenuPlugin : Plugin<RemoveDefaultMenuPlugin>
    {
        public override string QualifiedName => "com.yourname.remove-default-menu";
        public override string DisplayName    => "Remove Default Menu";

        protected override void Configure()
        {
            InPhase(BuildPhase.Transforming)
                .Run("Remove Default Menu Items", Execute);
        }

        private static void Execute(BuildContext ctx)
        {
            // コンポーネントを探す
            var component = ctx.AvatarRootObject
                .GetComponentInChildren<RemoveDefaultMenuComponent>();
            if (component == null) return;

            var descriptor = ctx.AvatarRootObject
                .GetComponent<VRCAvatarDescriptor>();
            if (descriptor == null) return;

            // ── メニュー項目の削除 ──
            var menu = descriptor.expressionsMenu;
            if (menu != null && component.itemNamesToRemove.Count > 0)
            {
                // 元アセットを壊さないようクローンして差し替え
                var cloned = Object.Instantiate(menu);
                descriptor.expressionsMenu = cloned;

                cloned.controls.RemoveAll(c =>
                    component.itemNamesToRemove.Contains(c.name));

                Debug.Log($"[RemoveDefaultMenu] メニュー項目を削除: " +
                          string.Join(", ", component.itemNamesToRemove));
            }

            // ── パラメーターの削除 ──
            if (component.removeParameters
                && component.parameterNamesToRemove.Count > 0)
            {
                var parameters = descriptor.expressionParameters;
                if (parameters != null)
                {
                    var clonedParams = Object.Instantiate(parameters);
                    descriptor.expressionParameters = clonedParams;

                    clonedParams.parameters = clonedParams.parameters
                        .Where(p => !component.parameterNamesToRemove
                                               .Contains(p.name))
                        .ToArray();
                }
            }

            Object.DestroyImmediate(component);
        }
    }
}