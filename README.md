# TempMonitor

基于 WPF + .NET 的工业设备温度监控系统,通过 Modbus RTU 协议采集温度数据,进行数据的实时显示与异常监控,报警管理

---

## 使用的框架和库

- .NET 8.0  
- WPF 
- CommunityToolkit.Mvvm 
- HandyControl 
- Microsoft.Extensions.DependencyInjection  
- Entity Framework Core  
- SQLite  
- Serilog 
- NModbus  

---

## 功能模块

### 1️⃣ 实时监控

![实时监控](./screenshots/TemperatureMonitor.png)

以卡片形式实时展示各个 Modbus 从站设备的温度数据,并通过醒目的颜色区分设备运行状态。

“刷新设备列表”按钮,用于在设备管理界面添加新的设备和点位后,手动从数据库读取最新配置,避免重启程序。

---

### 2️⃣ 报警记录

![报警记录](./screenshots/AlarmRecord.png)

记录所有温度超升和超降记录，支持：

- 单个从站设备筛选  
- 报警类型筛选  
- 开始时间 / 结束时间范围查询

---

### 3️⃣ 设备管理

![设备管理](./screenshots/DeviceManagement.png)

管理从站设备及点位配置：

- 未选中设备或点位时按钮不可用  
- COM 口和多点位设计为早期结构，实际未完全使用

---

## 系统架构

```text
TempMonitor
├── Data                            # 数据库配置
│   ├── Configurations              # 配置实体的数据库映射规则
│   ├── Entities                    # EFCore实体类
│   ├── AppDbContext.cs             # EFCore DbContext
│   └── AppDbContextFactory.cs      # 设计时工厂,用于在使用EFCore迁移时使用,程序运行时无关
│
├── Helpers                              
│   ├── LoggingStreamResource.cs    # 获得NModbus生成的报文包装器,用于记录报文日志
│   └── ViewModelBase.cs            # 视图模型基类
│
├── Migrations                      # EFCore生成的数据库迁移文件
│
├── Navigation                      # UI左侧导航对象
│
├── Services                        # 服务层   
│   ├── Interface                   # 某些可以替换实现的服务接口 降低耦合
│   ├── Runtime                     # 运行时对象,记录了运行时的所有有用信息
│
├── ViewModels                      # 视图模型
│
├── Views                           # 视图
│   ├── UserControls                # 用户控件
│
├── appsettings.json                # 配置文件 
```

## 🚀 运行方式

环境要求

- Windows 10/11 操作系统
- .NET 8.0 Runtime
- Visual Studio 2022

调试程序

- 克隆项目
- 还原 NuGet
- 生成数据库

确保安装： Microsoft.EntityFrameworkCore.Tools  
在Visual Studio的程序包管理器控制台 执行EFCore的 迁移命令生成数据库
```PowerShello
Update-Database
```
即可生成SQLite数据库文件,文件生成路径和文件名请修改appsettings.json配置文件

⚠️注意事项
- 确保串口存在（可使用虚拟串口工具）
- Debug时 使用LoggingStreamResource包装器 会抛出 TimeoutException .
这是因为不使用包装器时 TimeoutException 异常始终在第三方库内部传播,Visual Studio 会认为这是外部代码,通常不会中断调试.使用包装器后 Visual Studio 会认为用户代码中出现了 TimeoutException,于是中断调试提示异常.我已经在代码中注释掉了使用包装器的几行代码,如果需要让日志记录原始报文,请手动解开注释.

📌 后续计划
- 温度历史曲线分析界面 (完成)
- 支持 Modbus TCP (添加了ModbusTcp服务,在TCP通信测试界面 测试ModbusTcp服务功能)

👻 免责声明

本项目仅供个人学习技术与参考使用，不用于商业用途。

