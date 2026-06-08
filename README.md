# TempMonitor
基于 WPF + .NET 的工业设备温度监控系统，支持 Modbus RTU 通信、设备状态实时监控、SQLite 本地持久化以及 Serilog 日志记录。
## 项目简介
TempMonitor 是一个用于上位机温度监控系统，主要用于通过 RS485 / Modbus RTU 协议采集设备数据，并进行实时展示与异常监控。

## 使用的技术框架和组件
.NET 8.0 
WPF 
CommunityToolkit.Mvvm - MVVM 工具包，简化通知属性和命令的实现
HandyControl -  WPF 控件库，提供现代化的 UI 组件
Microsoft.Extensions.DependencyInjection - 微软官方提供的依赖注入容器
Entity Framework Core
SQLite
Serilog（日志系统）
NModbus

## 功能模块
1.实时监控
![实时监控](./screenshots/TemperatureMonitor.png)
以卡片形式实时展示各个Modbus从站设备的温度数据,并通过醒目的颜色区分设备运行状态
在设备管理界面添加新的设备和点位后,使用刷新设备列表按钮,从数据库读取最新的设备点位配置,避免配置完成需要重启程序.
2.报警记录
![报警记录](./screenshots/AlarmRecord.png)
记录所有温度超升和超降记录,提供单个从站设备,指定报警类型,开始时间与结束时间的范围查询,开始时间默认当天0点,结束时间默认当前时间.
3.设备管理
![设备管理](./screenshots/DeviceManagement.png)
管理从站设备的配置与每个设备的点位配置,未选中设备或点位时按钮不可用,COM口和多点位是在建表时不了解实际项目的设计,并没有用到多串口和多点位的功能

## 系统架构
TempMonitor
│├── Data                         # 数据库配置
│   ├── Configurations            # 每个实体类的数据库配置
│   ├── Entities                  # EFCore实体类
│   ├── AppDbContext.cs           # EFCore DbContext
│   └── AppDbContextFactory.cs    # 设计时工厂,用于在使用EFCore迁移时使用,程序运行时无关
│
├── Helpers                       # 帮助类
│   ├── LoggingStreamResource.cs  # 获得NModbus生成的原始报文包装器,记录日志帮助调试
│   └── ViewModelBase.cs          # 视图模型基类
│
├── Migrations                    # EFCore生成的数据库迁移文件
│
├── Navigation                    # 左侧导航对象
│
├── Services                      # 服务层     
│   ├── Interface                 # 接口 控制反转 降低耦合
│   ├── Runtime                   # 运行时对象,包含了运行时的所有有用信息
│
├── ViewModels                    # 视图模型
│
├── Views                         # 视图
│   ├── UserControls              # 用户控件
│
├── appsettings.json              # 配置文件 

## 🚀 运行方式
环境要求
Windows 10/11 操作系统
.NET 8.0 Runtime
Visual Studio 2022

1. 克隆项目
2. 还原 NuGet
确保引用了 Microsoft.EntityFrameworkCore.Tools 包  
用于在Visual Studio的程序包管理器控制台 执行EFCore的 迁移命令生成数据库
PM> Update-Database
即可生成sqlite数据库文件 文件生成路径和文件名请修改appsettings.json配置文件

⚠️注意事项
确保串口存在 设备没有串口可以使用虚拟串口助手 否则程序检测不到串口
使用Visual Studio调试运行程序时 
编译器提示 System.TimeoutException:“The operation has timed out.” 错误 按F5可以继续的话属于正常现象 使用Modbus Slave模拟从站设备 提供正确的 对应设备管理界面配置的设备点位
运行程序编译器则不会提示 System.TimeoutException:“The operation has timed out.”

📌 后续计划
1. 程序已经有温度变化过大立刻记录当前温度 + 固定时间记录温度快照的功能  后面会增加历史曲线分析界面
2. 支持 Modbus TCP

👻 免责声明
本项目仅供个人学习技术与参考使用，不用于商业用途。

