using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExitGames.Client.Photon;

public class PhotonManager : MonoBehaviour,IPhotonPeerListener
{
    //单例模式
    public  static PhotonManager instance;
    private PhotonPeer peer;

    public PhotonPeer Peer { get => peer; set => peer = value; }

    private void Awake()
    {
        instance = this;
        Peer = new PhotonPeer(this, ConnectionProtocol.Udp);
        Peer.Connect("127.0.0.1:8888", "ShootGame");

        //数据测试
        //Invoke(nameof(Temp), 0.5f);
    }

    void Temp()
    {
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add(75, "################################");

        //给服务器发送信息
        //操作码   操作参数   发送是否稳定
        //peer.OpCustom(7, data, true);
    }
    private void Update()
    {
        if (Peer != null)
        {
            //Debug.Log("启动客户端");
            Peer.Service();
        }
    }

    private void OnDestroy()
    {
        if (Peer != null)
            Peer.Disconnect();
    }
    //服务器发来的debug数据信息 会执行的函数
    public void DebugReturn(DebugLevel level, string message)
    {
        
    }
    //接收到服务器主动推送的事件  会执行的函数
    //比如：位置数据同步   私聊
    public void OnEvent(EventData eventData)
    {
        if (eventData.Code == 6)
        {
            Dictionary<byte, object> data = eventData.Parameters;
            Debug.Log("收到键为1的推送事件为" + data[1]);
            Debug.Log("收到键为2的推送事件为" + data[2]);
        }
    }
    //给服务器发送的请求后，服务器处理完成收到的响应函数  会执行的函数
    public void OnOperationResponse(OperationResponse operationResponse)
    {
        if (operationResponse.OperationCode == 7)
        {
            Dictionary<byte, object> data = operationResponse.Parameters;
            Debug.Log("收到键为1的响应为" + data[1]);
            Debug.Log("收到键为1的响应为" + data[2]);
        }            
    }
    //当前客户端连接服务器的状态发送改变的时候  执行函数
    public void OnStatusChanged(StatusCode statusCode)
    {
        Debug.Log(statusCode);
    }
}
