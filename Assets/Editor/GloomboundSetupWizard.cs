#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using StarterAssets;
using Cinemachine;

/// <summary>One-click scene setup for the existing Sharp Shooter player prefab.</summary>
public static class GloomboundSetupWizard
{
    [MenuItem("GLOOMBOUND/Convert Selected Player To Third Person")]
    static void ConvertSelectedPlayer()
    {
        GameObject player = Selection.activeGameObject;
        if (!player || !player.GetComponent<CharacterController>())
        {
            EditorUtility.DisplayDialog("GLOOMBOUND", "Select the Player root object (it must have a CharacterController) in the Hierarchy first.", "OK");
            return;
        }

        Undo.RegisterFullObjectHierarchyUndo(player, "Convert player to third person");
        ThirdPersonShooterController controller = player.GetComponent<ThirdPersonShooterController>();
        if (!controller) controller = Undo.AddComponent<ThirdPersonShooterController>(player);

        FirstPersonController firstPerson = player.GetComponent<FirstPersonController>();
        if (firstPerson) Undo.RecordObject(firstPerson, "Disable first person controller");
        if (firstPerson) firstPerson.enabled = false;

        ActiveWeapon activeWeapon = player.GetComponentInChildren<ActiveWeapon>(true);
        if (activeWeapon) { Undo.RecordObject(activeWeapon, "Disable first person weapon handler"); activeWeapon.enabled = false; }

        Camera mainCamera = Camera.main;
        if (mainCamera)
        {
            CinemachineBrain brain = mainCamera.GetComponent<CinemachineBrain>();
            if (brain) { Undo.RecordObject(brain, "Disable Cinemachine brain for direct third person camera"); brain.enabled = false; }
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty cameraProperty = so.FindProperty("gameplayCamera");
            if (cameraProperty != null) cameraProperty.objectReferenceValue = mainCamera;
            so.ApplyModifiedProperties();
        }

        EditorUtility.SetDirty(player);
        EditorSceneManager.MarkSceneDirty(player.scene);
        EditorUtility.DisplayDialog("GLOOMBOUND", "Third-person controller added. Press Play. Controls: WASD, mouse, Space, Shift, Ctrl, left mouse. If the character has no visible mesh, add/enable a character model under the Player object.", "Let's play");
    }
}
#endif
