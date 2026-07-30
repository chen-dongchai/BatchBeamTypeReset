BatchTypeReset

一个通用的 Revit 梁参数批量修改插件：自动读取选中梁族类型的所有参数，动态生成对应的输入控件，支持任意参数的单位转换与按楼层、类型、关键字批量筛选修改。

这是我的第一个Revit插件作品，所以你懂的，会有很多不完善的地方，采用的Winform界面，欢迎各位提出建议和批评🙏


！！！注意，使用Revit 2022开发！！！

  我还不会什么版本控制兼容之类，所以仅稳定支持revit 2022版
	
！！！（理论上讲，2022版本及以上的大概率也可也使用）（但低版本绝对无法使用！）


📌 项目背景

在revit中，如果想同时按 楼层和类型 筛选出 梁 进行类型替换需要逐个选中再修改，十分繁复

本插件支持 多重筛选 选出对应的梁，对其进行类型的 直接替换 或者 复制并修改类型参数再替换

核心价值为，不再需要单个点击筛选出梁构件， 可以通过 楼层、类型、类型名关键字 批量一次性选中对应梁 再进行类型与参数的修改替换，同时不局限于特定的梁族类
型，任何参数都可以自动适配。


🎯 功能特性

核心功能：

  梁筛选：
	
    按楼层筛选：支持按单个或多个勾选楼层筛选出梁
		
    按类型筛选：支持按单个或多个勾选类型筛选出梁
		
    按类型关键词筛选：自动选中类型名含有对应关键字的梁
		
    选中梁：按照上述三个筛选条件筛选出符合三个条件的梁（我写了一堆if，想想就好笑）
		
  类型选择：
	
    类型勾选框：在类型勾选框中选择你要替换为的类型作为模板（列表中是已经存在的梁类型）（没错，暂不支持新建，等我更新）
		
    类型确认键：选好类型之后点一下确认，进行确认选择再挑选替换方式
		
  两种替换模式：
	
    直接替换：直接替换为你选中的梁类型，不创建新类型
		
    修改参数并替换：复制选中的类型，在弹出的窗口中修改参数，点击确认后会新建类型并切换
		
用户交互：

  执行修改前会高亮显示选中的梁，清晰确认操作范围（确实有这个功能，但是我担心如果各位电脑不好且选中梁太多会稍微卡一下，有意见欢迎提出）
	
  操作成功会有反馈（这是当然的，加一个”worked“提示框罢了）
	

	
🖥️ 演示

演示视频链接：
https://www.bilibili.com/video/BV1vo3p6XEXx/?share_source=copy_web&vd_source=7f3ea92f098345ce31fc136c182c1d08

界面截图：
<img width="624" height="333" alt="屏幕截图 2026-07-30 104445" src="https://github.com/user-attachments/assets/43576993-d4da-4d47-b23e-de8a6bea2f1a" />
<img width="732" height="393" alt="屏幕截图 2026-07-30 104608" src="https://github.com/user-attachments/assets/af3e7e6c-81ab-4e65-884c-16b808d47b13" />


📦 安装

方式一：使用.msi安装包（会自动安装的Revit 2022版的目录下）（推荐）
  ⚠️使用前确保你具有Revit 2022版本
  1. 从 [Releases](https://github.com/chen-dongchai/BatchBeamTypeReset/releases) 下载最新的 `.msi` 安装包
  2. 双击安装，按照提示完成安装
  3. 插件将自动安装到 Revit 2022 的插件目录（C:\ProgramData\Autodesk\Revit\Addins\2022\）
  4. 重启 Revit，在 **附加模块** 下的 外部工具 选项卡中找到 **BatchTypeReset**（第一次使用会在重启Revit后弹出提示，点击总是载入或者载入一次即可）

方式二：手动安装

  1、将 `BatchTypeReset.dll` 和 `BatchTypeReset.addin` 复制到C:\ProgramData\Autodesk\Revit\Addins\2022\
	
  （如果你的Revit 2022 五脏俱全，仅需要这两个）（五脏俱全是指你具有Revitapi.dll和RevitApiUi.dll巴拉巴拉，正常情况都有）
	
  2、重启Revit（同样会弹出提示）

环境要求：
  Revit 2022
  Windows 10或更高版本


⚠️ 关于 .addin 文件的重要说明

本插件的 `.addin` 文件中，`<Assembly>` 路径固定为：

<Assembly>C:\ProgramData\Autodesk\Revit\Addins\2022\BatchTypeReset.dll</Assembly>

正常情况下，使用安装包安装后，.addin 文件和 .dll 文件会同时位于上述目录，插件可以正常加载。


⚠️如果安装后插件未出现，可能原因及解决方法：

  1、检查文件是否存在：打开 C:\ProgramData\Autodesk\Revit\Addins\2022\，确认 BatchTypeReset.dll 和 BatchTypeReset.addin 都存在
	
  2、检查 BatchTypeReset.addin 文件内容：用记事本打开 BatchTypeReset.addin 文件，确认 <Assembly> 路径与实际 BatchTypeReset.dll 路径一致
	
  3、如果路径不一致：手动将 <Assembly> 中的路径修改为实际 BatchTypeReset.dll 所在路径，保存文件后重启 Revit
	
  4、如果安装包安装位置不同：需要根据实际安装目录修改 BatchTypeReset.addin 中的路径
	


⚠️如果你想在更高版本的Revit使用该插件（大概率可行但不保证）

  这样的话只可手动安装（感谢你对该插件的执着追求）
	
  1、下载 `BatchTypeReset.dll` 和 `BatchTypeReset.addin`这两个文件
	
  2、将`BatchTypeReset.dll` 和 `BatchTypeReset.addin`这两个文件保存到对应的Revit的版本的目录下
	
     例如Revit 2022版本是 C:\ProgramData\Autodesk\Revit\Addins\2022\
		 
     如果你想在Revit 2023版本，那么就保存到C:\ProgramData\Autodesk\Revit\Addins\2023\
		
  3、使用记事本打开`BatchTypeReset.addin`
	
    将其中的<Assembly>C:\ProgramData\Autodesk\Revit\Addins\2022\BatchTypeReset.dll</Assembly>当中的地址
		
    修改为现在的BatchTypeReset.dll文件所在的位置
		
      例如如果是Revit 2023版本，那么就是<Assembly>C:\ProgramData\Autodesk\Revit\Addins\2023\BatchTypeReset.dll</Assembly>
			
  4、重启Revit，查看**附加模块** 下的 外部工具 选项卡中是否出现了插件
	
（如果发现出错，仔细检查addin文件是不是多打了个空格什么的，或者是不是哪一步出错了，如果确保正确但是仍旧不行，可能是你的Revit不具备完整的程序集）


🚀 使用方法

  （很简单很简单）
	
  1、安装完成后，点击 附加模块 找到 外部工具 下的BatchTypeReset
	
  2、根据三个筛选条件对要修改的梁进行筛选，然后点击 获取对应梁
	
  3、随后右侧下拉框会出现所有已存在的梁类型供你挑选，勾选一个梁类型后点击 确认选择
	
  4、确认选择之后，在下方有两个模式，点击 直接替换为该类型 则直接将选中的梁更换为该类型，点击 修改该类型参数并替换 则弹出新窗口
	
  5、如果点击了 修改该类型参数并替换 ，弹出的窗口为选择的类型的参数，从左到右从上到下依次排列，每个参数（除名称外）都具有 参数名，输入框，单位下拉框这三个玩意
		
  6、修改完毕后点击确认
	
  7、关闭插件（想再次使用请重新打开，避免报错）
	
注意事项：

  如果输入了无效值（如负数、非数字），插件会给出提示并阻止执行
	
  每个参数的单位下拉框会根据参数的实际类型自动设置默认单位
	


🛠️ 技术亮点！

  没什么亮点，哈哈，很普通简单粗糙的一个小插件，纯手搓，没有一行是ai写的，（别再问我为什么不用ai写了，用ai写我学什么）


📂 项目结构

  BatchBeamTypeReset/
	
  ├── BatchBeamTypeReset.sln          # 解决方案文件
	
  ├── BatchTypeReset/
	
  │   ├── BatchTypeReset.csproj       # 项目文件
	
  │   ├── BatchTypeReset.addin        # Revit 插件清单
	
  │   ├── Program.cs                  # 应用程序入口点（WinForms 启动入口）
	
  │   ├── Command.cs                  # IExternalCommand 入口（Revit 命令入口）
	
  │   ├── Utils.cs                    # 工具类（参数转换、单位处理等）
	
  │   ├── Form1.cs                    # 主窗体（类型选择、模式选择、参数展示）
	
  │   ├── Form1.Designer.cs           # 主窗体设计器文件
	
  │   ├── Form1.resx                  # 主窗体资源文件（布局、控件属性等）
	
  │   ├── Form2.cs                    # 参数输入窗体（动态生成控件）
	
  │   ├── Form2.Designer.cs           # 参数输入窗体设计器文件
	
  │   ├── Form2.resx                  # 参数输入窗体资源文件
	
  │   └── Properties/
	
  │       └── AssemblyInfo.cs
	
  ├── README.md

  ├── LICENSE
	
  └── .gitignore
	


🧪 开发与调试

（你真的想看我里面的*山代码吗（感动表情））

  克隆本仓库
	
  使用 Visual Studio 2022 打开 BatchBeamTypeReset.sln
	
  确保 .NET Framework 4.8 已安装
	
  编译项目（Release 模式）
	
  使用 AddInManager 或手动放置 .addin 文件进行调试


🤝 计划扩展

  （这么没啥卵用的插件应该不会有人催更我把）
	
  □ 增加参数修改日志记录（CSV 导出）
	
  □ 裂缝宽度验算（毕设方向）


📄 许可证

本项目采用 MIT 许可证，详情见 LICENSE 文件。


📧 联系方式

！！！有任何问题或者想法或者批评建议或者 纯纯只想唠嗑 都可以经过我的邮箱联系我！！！

邮箱：3368947934@qq.com

GitHub：chen-dongchai
