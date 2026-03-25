using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using baseSys.Audio.Sources;
using baseSys.Audio.Method;

public class AudioPlayer : MonoBehaviour {

    PlayMethod _player;

    /// <summary>
    /// 初始化播放清單
    /// </summary>
    /// <param name="thisObject"></param>
    /// <param name="type">播放器類型名稱</param>
    /// <param name="playlist">播放清單</param>
    /// <param name="fixValue">初始音量較正值</param>
    public AudioPlayer(GameObject thisObject, string typeName, Source[] bgmList, float fixValue)
    {
        _player = new PlayMethod(thisObject, typeName, bgmList, fixValue);
    }

    /// <summary>
    /// 播放聲音檔(覆蓋)
    /// </summary>
    /// <param name="name"></param>
    public void Play(string name)
    {
        _player.NextPlay(name);//覆蓋上一個撥放的音效，一次撥放一個音效
        //_player.ADDPlay(name);//增加撥放的音效，可撥放多個音效
    }

    /// <summary>
    /// 額外開放功能，播放聲音檔(堆疊)
    /// </summary>
    /// <param name="name"></param>
    public void ADDPlay(string name)
    {
        _player.ADDPlay(name);//增加撥放的音效，可撥放多個音效
    }

    /// <summary>
    /// 停止生音檔
    /// </summary>
    /// <param name="name"></param>
    public void Stop(string name)
    {
        _player.Stop(name);
    }

    /// <summary>
    /// 停止所有聲音
    /// </summary>
    public void StopAll()
    {
        _player.StopAll();
    }

    /// <summary>
    /// 重設音量較正值
    /// </summary>
    public void ResetValue(float value)
    {
        _player.ResetValue(value);
    }

    /// <summary>
    /// 靜音
    /// </summary>
    /// <param name="mute"></param>
    public void Mute(bool mute)
    {
        _player.OnMute(mute);
    }
}
