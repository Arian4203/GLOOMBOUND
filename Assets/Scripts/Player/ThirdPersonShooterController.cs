using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonShooterController : MonoBehaviour
{
    [SerializeField] Transform cameraPivot;
    [SerializeField] float cameraDistance=4.5f, cameraHeight=1.6f, mouseSensitivity=.12f, minPitch=-30f,maxPitch=65f;
    [SerializeField] float moveSpeed=4.5f,sprintSpeed=7f,jumpHeight=1.25f,gravity=-22f,dodgeSpeed=11f,dodgeDuration=.22f,turnSharpness=14f;
    [SerializeField] Camera gameplayCamera;
    [SerializeField] int shotDamage=1;
    [SerializeField] float shotRange=100f,shotsPerSecond=5f;
    [SerializeField] LayerMask shotMask=~0;
    [SerializeField] Animator animator;
    CharacterController controller;
    float yaw,pitch=12f,verticalVelocity,dodgeTimer,nextShotTime,nextDodge,cameraArm;
    Vector3 velocity,dodgeDirection;
    void Awake(){
        controller=GetComponent<CharacterController>();
        if(!GetComponent<SkeletonVisual>()) gameObject.AddComponent<SkeletonVisual>();
        GetComponent<SkeletonVisual>().enabled=true;
        if(!gameplayCamera) gameplayCamera=Camera.main;
        if(!cameraPivot) cameraPivot=new GameObject("ThirdPersonCameraPivot").transform;
        yaw=transform.eulerAngles.y; cameraArm=cameraDistance; LockCursor(true);
    }
    void Update(){
        var k=Keyboard.current; var m=Mouse.current; if(k==null||m==null)return;
        if(k.escapeKey.wasPressedThisFrame){LockCursor(false);return;}
        if(Cursor.lockState!=CursorLockMode.Locked){if(m.leftButton.wasPressedThisFrame)LockCursor(true);return;}
        var delta=m.delta.ReadValue()*mouseSensitivity; yaw+=delta.x; pitch=Mathf.Clamp(pitch-delta.y,minPitch,maxPitch);
        Vector2 input=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
        input=Vector2.ClampMagnitude(input,1); Vector3 direction=Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y);
        bool grounded=controller.isGrounded; bool sprint=k.leftShiftKey.isPressed;
        if(grounded&&verticalVelocity<0)verticalVelocity=-2;
        if(grounded&&k.spaceKey.wasPressedThisFrame)verticalVelocity=Mathf.Sqrt(jumpHeight*-2*gravity);
        if(grounded&&k.leftCtrlKey.wasPressedThisFrame&&Time.time>=nextDodge){dodgeDirection=direction.sqrMagnitude>.01f?direction.normalized:transform.forward;dodgeTimer=dodgeDuration;nextDodge=Time.time+.85f;}
        Vector3 target=direction*(sprint?sprintSpeed:moveSpeed);
        if(dodgeTimer>0){dodgeTimer-=Time.deltaTime;velocity=dodgeDirection*dodgeSpeed;}else velocity=Vector3.MoveTowards(velocity,target,(grounded?24f:8f)*Time.deltaTime);
        Vector3 facing=m.rightButton.isPressed||m.leftButton.isPressed?Quaternion.Euler(0,yaw,0)*Vector3.forward:velocity;
        if(facing.sqrMagnitude>.05f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),1-Mathf.Exp(-turnSharpness*Time.deltaTime));
        verticalVelocity+=gravity*Time.deltaTime; controller.Move((velocity+Vector3.up*verticalVelocity)*Time.deltaTime);
        if(animator&&animator.runtimeAnimatorController){foreach(var p in animator.parameters){if(p.name=="Speed"&&p.type==AnimatorControllerParameterType.Float)animator.SetFloat(p.name,velocity.magnitude/moveSpeed);if(p.name=="Grounded"&&p.type==AnimatorControllerParameterType.Bool)animator.SetBool(p.name,grounded);}}
        if(m.leftButton.isPressed&&Time.time>=nextShotTime&&gameplayCamera){nextShotTime=Time.time+1/Mathf.Max(.1f,shotsPerSecond);var hits=Physics.RaycastAll(gameplayCamera.ViewportPointToRay(new Vector3(.5f,.5f,0)),shotRange,shotMask,QueryTriggerInteraction.Ignore);System.Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));foreach(var hit in hits){if(hit.collider.transform.IsChildOf(transform))continue;var enemy=hit.collider.GetComponentInParent<EnemyHealth>();if(enemy)enemy.TakeDamage(shotDamage);break;}}
    }
    void LateUpdate(){
        if(!gameplayCamera||!cameraPivot)return;
        var rotation=Quaternion.Euler(pitch,yaw,0); var focus=transform.position+Vector3.up*cameraHeight;
        cameraPivot.SetPositionAndRotation(focus,rotation);
        Vector3 offset=rotation*new Vector3(.65f,.15f,-cameraDistance); float length=offset.magnitude; float allowed=length;
        foreach(var hit in Physics.SphereCastAll(focus,.2f,offset.normalized,length,~0,QueryTriggerInteraction.Ignore)){if(!hit.collider.transform.IsChildOf(transform))allowed=Mathf.Min(allowed,Mathf.Max(.2f,hit.distance-.12f));}
        cameraArm=allowed<cameraArm?allowed:Mathf.Lerp(cameraArm,allowed,1-Mathf.Exp(-12*Time.deltaTime));
        gameplayCamera.transform.SetPositionAndRotation(focus+offset.normalized*cameraArm,rotation);
    }
    public static void LockCursor(bool locked){Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked;}
}
