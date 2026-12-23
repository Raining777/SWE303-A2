using UnityEngine;
using Vuforia;

public sealed class ForestObserver : MonoBehaviour
{
    public GameObject campPrefab;
    [Min(.01f)] public float widthMetres=.15f;
    ImageTargetBehaviour target;
    GameObject model;
    void Awake() { VuforiaApplication.Instance.OnVuforiaStarted += Connect; }
    void OnDestroy() {
        if(target) target.OnTargetStatusChanged -= Visibility;
        if(VuforiaApplication.Instance!=null) VuforiaApplication.Instance.OnVuforiaStarted -= Connect;
    }
    void Connect(){
        if(target) return;
        var texture=Resources.Load<Texture2D>("ForestTrail");
        if(!texture || !texture.isReadable || !campPrefab){Debug.LogError("Missing readable image or model.");return;}
        target=VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(texture,widthMetres,"ForestTrail");
        if(!target){Debug.LogError("Could not create ForestTrail.");return;}
        model=Instantiate(campPrefab,target.transform,false);
        model.transform.localPosition=Vector3.zero;
        model.transform.localRotation=Quaternion.identity;
        model.transform.localScale=Vector3.one*(widthMetres/Mathf.Max(.0001f,Mathf.Abs(target.transform.lossyScale.x)));
        target.OnTargetStatusChanged+=Visibility;
        Visibility(target,target.TargetStatus);
    }
    void Visibility(ObserverBehaviour observer,TargetStatus status){
        if(model) model.SetActive(status.Status==Status.TRACKED);
    }
}
