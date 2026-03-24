using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;
using MenuRemover;

namespace MenuRemover.Editor
{
    [CustomEditor(typeof(RemoveDefaultMenuComponent))]
    public class RemoveDefaultMenuComponentEditor : UnityEditor.Editor
    {
        private bool _menuFoldout  = true;
        private bool _paramFoldout = false;

        public override void OnInspectorGUI()
        {
            // 操作対象のコンポーネントを取得
            var component = (RemoveDefaultMenuComponent)target;

            // アバターのDescriptorを取得
            var descriptor = component.GetComponentInParent<VRCAvatarDescriptor>();

            if (descriptor == null)
            {
                EditorGUILayout.HelpBox(
                    "VRCAvatarDescriptor が見つかりません。\n" +
                    "アバターのルートにコンポーネントをアタッチしてください。",
                    MessageType.Error);
                return;
            }

            var menu = descriptor.expressionsMenu;


            if (menu == null)
            {
                EditorGUILayout.HelpBox(
                    "Avatar Descriptor に Expressions Menu が設定されていません。",
                    MessageType.Warning);
            }
            else
            {
                _menuFoldout = EditorGUILayout.Foldout(
                    _menuFoldout, "削除するメニュー項目", true);

                if (_menuFoldout)
                {
                    EditorGUI.indentLevel++;

                    if (menu.controls == null || menu.controls.Count == 0)
                    {
                        EditorGUILayout.LabelField("メニュー項目がありません");
                    }
                    else
                    {
                        // メニューの各コントロールをループして表示
                        foreach (var control in menu.controls)
                        {
                            // このコントロールが削除リストに入っているか確認
                            bool isChecked = component.itemNamesToRemove
                                                      .Contains(control.name);


                            EditorGUILayout.BeginHorizontal();
                            DrawControlIcon(control.icon);

                            // チェックボックス + メニュー名
                            bool newChecked = EditorGUILayout.ToggleLeft(
                                control.name,
                                isChecked,
                                GUILayout.MinWidth(150));

                            // コントロール種類をグレーで表示（参考情報）
                            var typeStyle = new GUIStyle(EditorStyles.miniLabel)
                            {
                                normal = { textColor = Color.gray }
                            };
                            EditorGUILayout.LabelField(
                                GetControlTypeLabel(control.type),
                                typeStyle,
                                GUILayout.Width(90));

                            EditorGUILayout.EndHorizontal();
                            // -----------------------------------------

                            // チェック状態が変わった場合、リストを更新
                            if (newChecked != isChecked)
                            {
                                // Undoに記録（Ctrl+Zで戻せるようにする）
                                Undo.RecordObject(component, "Toggle Menu Item");

                                if (newChecked)
                                    component.itemNamesToRemove.Add(control.name);
                                else
                                    component.itemNamesToRemove.Remove(control.name);

                                // 変更をUnityに通知（保存されるようにする）
                                EditorUtility.SetDirty(component);
                            }
                        }

                        // 「全選択」「全解除」ボタン
                        EditorGUILayout.Space(4);
                        EditorGUILayout.BeginHorizontal();
                        GUILayout.Space(EditorGUI.indentLevel * 15);

                        if (GUILayout.Button("全て選択", GUILayout.Height(20)))
                        {
                            Undo.RecordObject(component, "Select All Menu Items");
                            component.itemNamesToRemove.Clear();
                            foreach (var c in menu.controls)
                                component.itemNamesToRemove.Add(c.name);
                            EditorUtility.SetDirty(component);
                        }
                        if (GUILayout.Button("全て解除", GUILayout.Height(20)))
                        {
                            Undo.RecordObject(component, "Deselect All Menu Items");
                            component.itemNamesToRemove.Clear();
                            EditorUtility.SetDirty(component);
                        }

                        EditorGUILayout.EndHorizontal();
                    }

                    EditorGUI.indentLevel--;
                }
            }

            EditorGUILayout.Space(8);

            _paramFoldout = EditorGUILayout.Foldout(
                _paramFoldout, "パラメーターの削除設定", true);

            if (_paramFoldout)
            {
                EditorGUI.indentLevel++;
                bool newRemoveParams = EditorGUILayout.Toggle(
                    "パラメーターも削除する",
                    component.removeParameters);

                if (newRemoveParams != component.removeParameters)
                {
                    Undo.RecordObject(component, "Toggle Remove Parameters");
                    component.removeParameters = newRemoveParams;
                    EditorUtility.SetDirty(component);
                }

                if (component.removeParameters)
                {
                    var parameters = descriptor.expressionParameters;

                    if (parameters == null || parameters.parameters == null
                        || parameters.parameters.Length == 0)
                    {
                        EditorGUILayout.LabelField("パラメーターが設定されていません");
                    }
                    else
                    {
                        EditorGUILayout.Space(2);
                        EditorGUILayout.LabelField(
                            "削除するパラメーター：",
                            EditorStyles.boldLabel);

                        foreach (var param in parameters.parameters)
                        {
                            bool isChecked = component.parameterNamesToRemove
                                                      .Contains(param.name);

                            EditorGUILayout.BeginHorizontal();

                            bool newChecked = EditorGUILayout.ToggleLeft(
                                param.name, isChecked, GUILayout.MinWidth(150));

                            var typeStyle = new GUIStyle(EditorStyles.miniLabel)
                            {
                                normal = { textColor = Color.gray }
                            };
                            EditorGUILayout.LabelField(
                                param.valueType.ToString(),
                                typeStyle,
                                GUILayout.Width(50));

                            EditorGUILayout.EndHorizontal();

                            if (newChecked != isChecked)
                            {
                                Undo.RecordObject(component, "Toggle Parameter");
                                if (newChecked)
                                    component.parameterNamesToRemove.Add(param.name);
                                else
                                    component.parameterNamesToRemove.Remove(param.name);
                                EditorUtility.SetDirty(component);
                            }
                        }
                    }
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(8);

            if (component.itemNamesToRemove.Count > 0
                || (component.removeParameters
                    && component.parameterNamesToRemove.Count > 0))
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("ビルド時に削除されます：");

                if (component.itemNamesToRemove.Count > 0)
                {
                    sb.AppendLine("  [メニュー]");
                    foreach (var name in component.itemNamesToRemove)
                        sb.AppendLine($"    ・{name}");
                }

                if (component.removeParameters
                    && component.parameterNamesToRemove.Count > 0)
                {
                    sb.AppendLine("  [パラメーター]");
                    foreach (var name in component.parameterNamesToRemove)
                        sb.AppendLine($"    ・{name}");
                }

                EditorGUILayout.HelpBox(sb.ToString(), MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "削除するものが選択されていません。",
                    MessageType.None);
            }
        }

        private static void DrawControlIcon(Texture2D icon)
        {
            if (icon != null)
            {
                GUILayout.Label(icon,
                    GUILayout.Width(18), GUILayout.Height(18));
            }
            else
            {
                // アイコンなしの場合はスペースで幅を合わせる
                GUILayout.Space(22);
            }
        }

        private static string GetControlTypeLabel(
            VRCExpressionsMenu.Control.ControlType type)
        {
            return type switch
            {
                VRCExpressionsMenu.Control.ControlType.Button       => "[Button]",
                VRCExpressionsMenu.Control.ControlType.Toggle       => "[Toggle]",
                VRCExpressionsMenu.Control.ControlType.SubMenu      => "[SubMenu]",
                VRCExpressionsMenu.Control.ControlType.TwoAxisPuppet   => "[2軸Puppet]",
                VRCExpressionsMenu.Control.ControlType.FourAxisPuppet  => "[4軸Puppet]",
                VRCExpressionsMenu.Control.ControlType.RadialPuppet    => "[Radial]",
                _ => "[Unknown]"
            };
        }
    }
}