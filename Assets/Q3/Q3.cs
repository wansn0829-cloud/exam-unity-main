using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

/**
**该题目校招岗位可以不作答，社招需要作答。**

按照要求在 {@link Q3.onStartBtnClick} 中编写一段异步任务处理逻辑，具体执行步骤如下：
1. 调用 {@link Q3.loadConfig} 加载配置文件，获取资源列表
2. 根据资源列表调用 {@link Q3.loadFile} 加载资源文件
3. 资源列表中的所有文件加载完毕后，调用 {@link Q3.initSystem} 进行系统初始化
4. 系统初始化完成后，打印日志

附加要求
1. 加载文件时，需要做并发控制，最多并发 3 个文件
2. 加载文件时，需要添加超时控制，超时时间为 3 秒
3. 加载文件失败时，需要对单文件做 backoff retry 处理，重试次数为 3 次
4. 对错误进行捕获并打印输出
*/

public class Q3 : MonoBehaviour
{
    private const int MaxTryCounts = 3;     
    private const int Timeout = 3000;    
    private const int Backoff= 200;  

    public async void OnStartBtnClick()
    {
        try
        {
            string[] files = await LoadConfig();
            using (var semaphores = new SemaphoreSlim(3))                    
            {
                var tasks = files.Select(f => LoadFileWithRetry(f, semaphores));
                await Task.WhenAll(tasks);                            
            }
            await InitSystem();
            Debug.Log("InitSystem finished!");
        }
        catch (Exception e)
        {
            Debug.Log($"error: {e.Message}");
        }
    }

 /// <summary>
 /// 加载单个文件，最多等3秒，最多尝试3次，
 /// </summary>
 /// <param name="file"></param>
 /// <param name="gate"></param>
 /// <returns></returns>
    private async Task LoadFileWithRetry(string file, SemaphoreSlim silms)
    {
        Exception lastError = null;
        for (int attempt = 1; attempt <= MaxTryCounts; attempt++)             
        {
            await silms.WaitAsync();                                      
            try
            {
                var t = LoadFile(file);
                if (t == await Task.WhenAny(t, Task.Delay(Timeout)))
                {
                    //3秒内成功
                    await t;       
                    return;
                }
                lastError = new TimeoutException($"{file} {attempt}try timeout");        // 3 秒未完成
            }
            catch (Exception e)
            {
                lastError = e;
            }                          
            finally {
                silms.Release();
            }                                    

            Debug.Log($"{file} attempt {attempt} failed: {lastError.Message}");

            //backoff retry 退避时间指数级增长 200ms → 400ms→800ms
            if (attempt < MaxTryCounts)
                await Task.Delay(Backoff * (1 << (attempt - 1)));
        }

        // 加载失败宣布
        Debug.Log($"{file} gave up after {MaxTryCounts} attempts: {lastError?.Message}");
    }

    // #region 以下是辅助测试题而写的一些 mock 函数，请勿修改

    /// <summary>
    /// 加载配置文件
    /// </summary>
    /// <returns>文件列表</returns>
    public async Task<string[]> LoadConfig()
    {
        Debug.Log("load config start");
        await Task.Delay(1000);
        if (Random.value > 0.01f)
        {
            Debug.Log("load config success");
            string[] files = new string[100];
            for (int i = 0; i < 100; i++)
            {
                files[i] = $"file-{i}";
            }
            return files;
        }
        else
        {
            Debug.Log("load config failed");
            throw new System.Exception("Load config failed");
        }
    }

    /// <summary>
    /// 加载文件
    /// </summary>
    /// <param name="file">文件名</param>
    /// <returns></returns>
    public async Task LoadFile(string file)
    {
        Debug.Log($"load file start: {file}");
        await Task.Delay(Random.Range(1000, 5000));
        if (Random.value > 0.01f)
        {
            Debug.Log($"load file success: {file}");
        }
        else
        {
            Debug.Log($"load file failed: {file}");
            throw new System.Exception($"Load file failed: {file}");
        }
    }

    /// <summary>
    /// 初始化系统
    /// </summary>
    /// <returns></returns>
    public async Task InitSystem()
    {
        Debug.Log("init system start");
        await Task.Delay(1000);
        Debug.Log("init system success");
    }

    // #endregion
}
