using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Common;

public class UIManager : MonoBehaviour
{
    //登录界面的引用变量
    private Transform LoginPanel;
    private InputField UsernameIF, PasswordIF;
    private Button LoginBtn, RegisterBtn;
    private Text TipPanel;

    private void Start()
    {
        LoginPanel = transform.Find("LoginPanel");
        UsernameIF = LoginPanel.Find("UsernameText/UsernameIF").GetComponent<InputField>();
        PasswordIF = LoginPanel.Find("PasswordText/PasswordIF").GetComponent<InputField>();
        LoginBtn = LoginPanel.Find("LoginBtn").GetComponent<Button>();
        RegisterBtn = LoginPanel.Find("RegisterBtn").GetComponent<Button>();
        TipPanel = LoginPanel.Find("TipPanel").GetComponent<Text>();

        LoginBtn.onClick.AddListener(OnLoginBtn);
        RegisterBtn.onClick.AddListener(OnRegisterBtn);
        HideTip();
    }

    //登录按钮的执行事件

    private void OnLoginBtn()
    {
        if (string.IsNullOrEmpty(UsernameIF.text))
        {
            ShowTip("输入的用户名不能为空");
            return;
        }
        if (string.IsNullOrEmpty(PasswordIF.text))
        {
            ShowTip("输入的密码不能为空");
            return;
        }

        //向服务器发送登录请求
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add((byte)ParameterCode.Username, UsernameIF.text);
        data.Add((byte)ParameterCode.Password, PasswordIF.text);
        PhotonManager.instance.Peer.OpCustom((byte)OperationCode.Login, data, true);
    }

    private void OnRegisterBtn()
    {

    }

    private void ShowTip(string value)
    {
        TipPanel.text = value;
        TipPanel.gameObject.SetActive(true);
        Invoke(nameof(HideTip), 2.5f);
    }

    private void HideTip()
    {
        TipPanel.gameObject.SetActive(false);
    }
}
