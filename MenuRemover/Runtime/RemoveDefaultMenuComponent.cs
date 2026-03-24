using System;
using System.Collections.Generic;
using UnityEngine;
using VRC.SDKBase;

namespace MenuRemover
{
    [AddComponentMenu("MenuRemover/Remove Default Menu")]
    public class RemoveDefaultMenuComponent : MonoBehaviour,IEditorOnly
    {
        // -----------------------------------------------------------------
        // ビルド時に「削除する」とマークされたメニュー項目の名前リスト
        // （Editorスクリプトがここに書き込み、Pluginがここを読む）
        // -----------------------------------------------------------------
        public List<string> itemNamesToRemove = new List<string>();

        // パラメーターも削除するか
        public bool removeParameters = true;

        // 削除対象のパラメーター名リスト
        public List<string> parameterNamesToRemove = new List<string>
        {
            "VRCEmote",
            "VRCFaceBlendH",
            "VRCFaceBlendV"
        };
    }
}