// -*- coding: utf-8 -*-
___f=function(){
jQuery.validator.messages.required="Required"
jQuery.validator.messages.email="Not an email address"
jQuery.validator.messages.date="Please input a valid data."
jQuery.validator.messages.dateISO="Please input a valid (ISO) date: yyyy-mm-dd."
jQuery.validator.messages.wZBaseDateField="Please input a valid date: yyyy-mm-dd."
jQuery.validator.messages.wZBaseDateTimeField="Please input a valid date: yyyy-mm-dd hh:mm:ss."
jQuery.validator.messages.wZBaseTimeField="Please input valid time: hh:mm:ss."
jQuery.validator.messages.wZBaseIntegerField="Please input an integer."
jQuery.validator.messages.number="Please input a valid value."
jQuery.validator.messages.digits="Only numeric allowed"
jQuery.validator.messages.equalTo="Different"
jQuery.validator.messages.minlength=$.validator.format("at least {0} character(s)")
jQuery.validator.messages.maxlength=$.validator.format("at most {0} character(s)")
jQuery.validator.messages.rangelength=$.validator.format("between {0} and {1} characters")
jQuery.validator.messages.range=$.validator.format("between {0} and {1}")
jQuery.validator.messages.max=$.validator.format("Please input a value not larger than {0}.")
jQuery.validator.messages.min=$.validator.format("Please input a value not smaller than {0}.")
jQuery.validator.messages.xPIN="only numeric or letter allowed"
jQuery.validator.messages.xNum="only numeric allowed"
jQuery.validator.messages.xMobile="Wrong mobile phone No."
jQuery.validator.messages.xTele="Wrong fixed-line telephone No."
jQuery.validator.messages.xSQL="\" or \' not allowed."
}

___f();

if(typeof(catalog)=="undefined") {catalog={}}

//in file--D:\trunk\units\adms\mysite/templates\advenquiry.html
catalog["请选择一个字段"] = "Please select a filed.";
catalog["'满足任意一个' 值域必须是以','隔开的多个值"] = "Only multiple value divided with ',' can meet any ' value range.";
catalog["输入的值错误"] = "Wrong input value";
//in file--D:\trunk\units\adms\mysite/templates\base_page_frame.html
catalog["确定注销系统?"] = "Are you sure you want to log out the system?";
catalog["通讯失败"] = "Failure";
catalog["确定"] = "OK";
catalog["确认"] = "OK";
//in file--D:\trunk\units\adms\mysite/templates\data_edit.html
catalog["日志"] = " Logs";
//in file--D:\trunk\units\adms\mysite/templates\data_list.html
//in file--D:\trunk\units\adms\mysite/templates\DbBackupLog_list.html
catalog["请选择一条历史备份记录!"] = "Please select a backup entry history.";
catalog["还原成功!"] = "Restoration successful.";
//in file--D:\trunk\units\adms\mysite/templates\DbBackupLog_opform_OpBackupDB.html
catalog["间隔时间不能超过一年"] = "Interval must not exceed one year.";
catalog["间隔时间不能小于24小时"] = "Interval must not be less than 24 hours.";
catalog["在当前时间的一个小时内只能备份一次"] = "Backup can be done only once within one hour of current time!";
catalog["请先在服务控制台中设置数据库备份路径"] = "Please set the database backup path in the service console first";
//in file--D:\trunk\units\adms\mysite/templates\DbBackupLog_opform_OpInitDB.html
catalog["全部"] = "All";
//in file--D:\trunk\units\adms\mysite/templates\restore.html
catalog["数据格式必须是json格式!"] = "The data must be in json format.";
//in file--D:\trunk\units\adms\mysite\iclock\templates\Area_opform_OpAdjustArea.html
catalog["请选择人员!"] = "Please select a person!";
catalog["考勤"] = "Attendance";
//in file--D:\trunk\units\adms\mysite\iclock\templates\Device_edit.html
catalog["设备名称不能为空"] = "The name of device must not be empty.";
catalog["设备序列号不能为空"] = "The device serial No. must not be empty.";
catalog["通讯密码必须为数字"] = "The communication password must be a numeric.";
catalog["请输入一个有效的IPv4地址"] = "Please input a valid IPv4 address.";
catalog["请输入一个有效的IP端口号"] = "Please input a valid IP port No..";
catalog["请输入一个RS485地址"] = "Please input a RS485 address.";
catalog["RS485地址必须为1到63之间的数字"] = "A RS485 address must be a numeric between 1 and 63.";
catalog["请选择串口号"] = "Please select a serial port No..";
catalog["请选择波特率"] = "Please select a baud rate.";
catalog["请选择设备所属区域"] = "Please select an area for the device.";
catalog["串口：COM"] = "Serial port COM";
catalog[" 的RS485地址："] = "'s RS485 address";
catalog[" 已被占用！"] = " has been occupied!";
catalog[" 已添加过波特率不为："] = " has added the device not with the baudrate:";
catalog[" 的设备！同一个串口下不允许存在多个波特率不同的设备。请重新选择波特率！"] = ". Please make sure that one serial port can only exist devices with the same baudrate and choose the baudrate again!";
catalog["后台通讯忙，请稍后重试！"] = "Background communication is busy, please try again later!";
catalog["提示：设备连接成功，但获取设备扩展参数失败，继续添加？"] = "Tip: The device is connected successfully, but failed to get the extended parameters for device, Continue to add?";
catalog["提示：设备连接成功，但控制器类型与实际不符，将修改为"] = "Tip: The device is connected successfully, but the type of the access control panel differs from the actual one, modify it to ";
catalog["门控制器，继续添加？"] = "door(s) control panel. Continue to add?";
catalog["提示：设备连接成功，确定后将添加设备！"] = "Tip: The device is connected successfully,and types of the access control panels match. Add the device after confirmation!";
catalog["提示：设备连接失败（错误码："] = "Tip: The device fails to be connected (error code:";
catalog["），确定添加该设备？"] = "). Are you sure you want to add this device?";
catalog["提示：设备连接失败（原因："] = "Tip: The device fails to be connected (cause: ";
catalog["您选择了[新增时删除设备中数据]，系统将自动删除设备中的数据(事件记录除外)，确定要继续？"] = "You have checked [Clear Data in the Device when Adding], the system will automatically clear the data (except the event log) in the device, sure to continue?";
catalog["您没有选择[新增时删除设备中数据]，该功能仅用于系统功能演示和测试。请及时手动同步数据到设备，以确保系统中和设备中权限一致，确定要继续？"] = "You haven't checked [Clear Data in the Device when Adding], this function is only used for demonstration and testing of the system. Please synchronize the data to the device manually, to ensure the consistency of the levels in system and device, sure to continue?";
catalog["编辑设备信息("] = "edit device information";
catalog["对不起，您没有访问该页面的权限，不能浏览更多信息！"] = "Sorry, you are not authorized to visit this page, so you cannot browse more information!";
//in file--D:\trunk\units\adms\mysite\iclock\templates\Dev_RTMonitor.html
catalog["确定要清除命令队列？"] = "Are you sure to clear command queues?";
catalog["清除缓存命令成功！请及时手动同步数据到设备，以确保系统中和设备中权限一致！"] = "The cache commands are cleared successfully!Please synchronize the data to the device manually, to ensure the consistency of the levels in system and device!";
catalog["清除缓存命令失败!"] = "The cache commands are not cleared successfully!";
//in file--D:\trunk\units\adms\mysite\att\templates\att_USER_OF_RUN.html
catalog["员工排班表"] = "Personnel Schedule Table";
catalog["临时排班表"] = "Temporary Schedule Table";
catalog["排班时间段详细明细"] = "Schedule shift TimeTable details";
catalog["排班时间段详细明细(仅显示三个月)"] = "schedule shift TimeTable details (only three months)";
catalog["排班时间段详细明细(仅显示到年底)"] = "schedule shift TimeTable details (only to year-end";
//in file--D:\trunk\units\adms\mysite\att\templates\NUM_RUN_edit.html
catalog["请选择时段"] = "Select shift TimeTable";
catalog["选择日期"] = "Select date";
catalog["第"] = "No.";
catalog["天"] = "day";
catalog["周的周期不能大于52周"] = "A weekly period must not exceed 52 weeks.";
catalog["月的周期不能大于12个月"] = "A monthly period must not exceed 12 months.";
catalog["第"]="No.";
catalog["天"] = "day";
//in file--D:\trunk\units\adms\mysite\att\templates\NUM_RUN_list.html
catalog["时间段明细"] = "Shift TimeTable details";
catalog["确定删除该时段吗？"] = "Are you sure you want to delete this shift TimeTable?";
catalog["操作失败 {0} : {1}"] = "operation failure {0} : {1}";
//in file--D:\trunk\units\adms\mysite\att\templates\NUM_RUN_opform_OpAddTimeTable.html
catalog["已选择"] = "selected";
//in file--D:\trunk\units\adms\mysite\att\templates\USER_OF_RUN_opform_OpAddTempShifts.html
catalog["日期格式输入错误"] = "Incorrect date format";
catalog["日期格式不正确！"] = "The date format is incorrect!"
catalog["夏令时名称不能为空！"] = "The DST name must not be null!"
catalog["起始时间不能和结束时间相等！"] = "Start time must not be equal to the end time!";
//in file--D:\trunk\units\adms\mysite\att\templates\USER_OF_RUN_opform_OpAddUserOfRun.html
catalog["请选择一个班次"] = "Select a shift";
catalog["结束日期不能小于开始日期!"] = "End date not be earlier than start date!";
catalog["请输入开始日期和结束日期! "] = "Please input start date and end date.";
catalog["只能设置一个班次! "] = "You can only set one shift.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccAntiBack_edit.html
catalog["当前选择设备的扩展参数获取失败，无法对该设备进行反潜设置！"] = "The current selected device fails to obtain extension parameter, so Anti-Passback setting is unavailable to the device.";
catalog["读取到错误的设备信息，请重试！"] = "Wrong device information is read. Please try again!";
catalog["或"] = " or ";
catalog["反潜"] = " Anti-Passback";
catalog["读头间反潜"] = "Anti-Passback between readers";
catalog["反潜"] = " Anti-Passback";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccAntiBack_list.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccDoor_edit.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccFirstOpen_edit.html
catalog["当前门:"] = "Current Door:";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccFirstOpen_list.html
catalog["删除开门人员"] = "Delete an opening person";
catalog["请先选择要删除的人员！"] = "First select the person you want to delete.";
catalog["确认要从首卡常开设置信息中删除开门人员？"] = "Are you sure to delete the opening person from the first card always-open setting information?";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccFirstOpen_opform_OpAddEmpToFCOpen.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccInterLock_edit.html
catalog["当前选择设备的扩展参数获取失败，无法对该设备进行互锁设置！"] = "The current selected device fails to obtain extension parameter, so interlock setting is unavailable to the device.";
catalog["门:"] = "Door: ";
catalog["与"] = "and";
catalog["互锁"] = " Interlock";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccInterLock_list.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccLevelSet_list.html
catalog["数据下载进度"] = "Data Downloading Progress";
catalog["设备名称"] = "Device Name";
catalog["总进度"] = "Total Progress";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccLevelSet_opform_OpAddEmpToLevel.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccLinkageIO_edit.html
catalog["当前选择设备的扩展参数获取失败，无法对该设备进行联动设置！"] = "The current selected device fails to obtain extension parameter, so linkage setting is unavailable to the device.";
catalog["当前选择设备的扩展参数异常,请删除设备并重新添加后重试！"] = "The current selected device has exceptional extension parameter. Please delete and re-add the device before trying again.";
catalog["请输入联动设置名称！"] = "Please input a linkage setting name.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccLinkageIO_list.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccMap_edit.html
catalog["请选择地图！"] = "Please choose the map!";
catalog["图片格式无效！"] = "Invalid picture format!";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccMoreCardEmpGroup_list.html
catalog["浏览多卡开门人员组："] = "Browse Multi-Card opening personnel group:";
catalog[" 的人员"] = " member";
catalog["当前不存在多卡开门人员组"] = "There is no Multi-Card opening personnel group at present.";
catalog["删除人员"] = "Delete a person";
catalog["确认要从多卡开门人员组中删除人员？"] = "Are you sure you want to delete the person from the Multi-Card opening personnel group?";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccMoreCardEmpGroup_opform_OpAddEmpToMCEGroup.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccMoreCardSet_edit.html
catalog["请至少在一个组内填入开门人数！"] = "Please input a number of opening personnel in one group at least.";
catalog["至少两人同时开门！"] = "Min. two persons can open the door at the same time!";
catalog["最多五人同时开门！"] = "Max. five persons can open the door at the same time!";
catalog["人"] = "Person";
catalog["您还没有设置多卡开门人员组！请先添加！"] = "You have not set any Multi-Card opening personnel group. Please add one first.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccMoreCardSet_list.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccTimeSeg_edit.html
catalog["请在文本框内输入有效的时间！"] = "Please input valid time in the field.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\AccWiegandFmt_list.html
catalog["对不起,您没有韦根卡格式设置的权限,不能进行当前操作！"] = "Sorry, you have no right to set the Wiegand card format, and cannot perform the current operation.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Door_Mng.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Door_Set.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Electro_Map.html
catalog["添加门到当前地图"] = "Add doors onto the current map";
catalog["请选择要添加的门！"] = "Please choose doors you want to add!";
catalog["确定要删除当前电子地图："] = "Confirm to delete the current map: ";

//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_EmpLevel_Byemp.html
catalog["浏览人员："] = "Browse personnel:";
catalog[" 所属权限组"] = " access level";
catalog["当前不存在人员"] = "No person now";
catalog["删除所属权限组"] = "Delete access level";
catalog["请先选择要删除的权限组！"] = "Please select the access level you want to delete.";
catalog["确认要删除人员所属权限组？"] = "Are you sure you want to delete the access level?";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_EmpLevel_Bylevel.html
catalog["数据处理进度"] = "Data Processing Progress";
catalog["浏览权限组："] = "Browse access level ";
catalog[" 的开门人员"] = " opening personnel";
catalog["当前不存在权限组"] = "No access level now";
catalog["从权限组中删除"] = "Delete from access level";
catalog["权限组列表"]="Access Level List";
catalog["门列表"]="Doors List"
catalog["人员列表"]="Personnel List"
catalog["浏览 "]="Browse "
catalog["可以进出的门"]=" having Level to Access"
catalog["当前不存在人员"]="No Personnel"
catalog["以人员查询"]="By Personnel"
catalog["以门查询"]="By Door "
catalog["以权限组查询"]="By Access Level"
catalog["确认要从权限组中删除人员？"] = "Are you sure you want to delete the person from the access level?";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Monitor_All.html
catalog["远程开门"] = "Remote Open";
catalog["选择开门方式"] = "Choose Door Opening Mode";
catalog["开门："] = "Open the Door for ";
catalog[" 秒"] = " Second(s)";
catalog["常开"] = "Normal Open";
catalog["启用当天常开时间段"] = "Enable Intraday Passage Mode Time Zone";
catalog["远程关门"] = "Remote Close";
catalog["选择关门方式"] = "Choose Door Closing Mode";
catalog["关门"] = "Close the Door";
catalog["禁用当天常开时间段"] = "Disable Intraday Passage Mode Time Zone";
catalog["发送请求失败！"] = "Failed to send request!";
catalog["发送请求成功！"] = "Request successfully sent!";
catalog["发送请求失败，请重试！"] = "Failed to send request! Please try again!";
catalog["当前没有符合条件的门！"] = "There is no door that meets the condition.";
catalog["请输入有效的开门时长！必须为1-254间的整数！"] = "Please enter a valid door-opened interval! Must be an integer between 1-254!";
catalog["禁用"] = "Disabled";
catalog["离线"] = "Offline";
catalog["报警"] = "Alarm";
catalog["门开超时"] = "Opening Timeout";
catalog["关闭"] = "Closed";
catalog["打开"] = "Opened";
catalog["无门磁"] = "No Door Sensor";
catalog["当前设备状态不支持该操作！"] = "Current device status does not support this operation!";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Reportform.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Reportform_alarm.html
catalog["导出报表"] = "Export Report";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Reportform_allevent.html
catalog["设置定时获取记录时间"] = "Set the time for obtaining new entries";
catalog["每天"] = "Obtain new entries ";//特殊翻译请核对页面
catalog[" 点自动从设备获取新记录"] = " o'clock each day automatically.";
catalog["注：请确保服务器在设置的时间点处于开机状态。"] = "Note: Make sure the server is turned on during the time you set.";
catalog["定时下载记录时间设置成功！该设置将在软件服务或者操作系统重启后生效！"] = "Setting the time succeed! The settings will take effect after rebooting the software service or the operating system";
catalog["定时下载记录事件设置失败！请重试！"] = "Setting the time failed! Please try again!";
catalog["请输入有效的时间点(0-23)！"] = "Please input a valid time(0-23)!";
catalog["无"] = "None";
catalog["注：1.请确保服务器在设置的时间点处于开机状态。<br/> 2.如需设置多个时间点，请以逗号分开。"] = "Note: 1.Please ensure that the server is turned on in the set time. <br/> 2. To set multiple time points, separated by commas.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Acc_Reportform_emplevel.html
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Device_opform_OpChangeIPOfACPanel.html
catalog["请输入有效的IPv4地址！"] = "Please input a valid IPv4 address.";
catalog["请输入有效的网关地址！"] = "Please input a valid gateway address.";
catalog["请输入有效的子网掩码！"] = "Please input a valid subnet mask.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Device_opform_OpCloseAuxOut.html
catalog["获取设备扩展参数失败，当前操作不可用！"] = "Failed to obtain the extended parameters for device, the current operation is not available!";
catalog["请选择要关闭的辅助输出点！"] = "Please check the auxiliary port you want to close.";
//in file--D:\trunk\units\adms\mysite\iaccess\templates\Device_opform_OpSearchACPanel.html
catalog["退出"] = "Exit";
catalog["正在搜索中,请等待!"] = "Searching. Please wait!";
catalog["当前共搜索到的门禁控制器总数为："] = "The total number of access control panels found now is:";
catalog["自定义设备名称"] = "Customize Device Name";
catalog["新增时删除设备中数据"] = "Clear Data in the Device when Adding";
catalog["设备名称不能为空，请重新添加设备！"] = "The device name must not be empty. Please add a device again.";
catalog["的设备添加成功！"] = " device is added successfully!";
catalog["已添加设备数："] = "number of devices added";
catalog["IP地址："] = "IP address";
catalog[" 已存在！"] = "already exist!";
catalog["序列号："] = "Serial No.";
catalog["IP地址为："] = "IP address:";
catalog[" 的设备添加失败！原因："] = " failed to be added, reason: ";
catalog[" 的设备添加失败！"] = " device fails to be added!";
catalog[" 的设备添加异常！"] = " device is added exceptionally.";
catalog["的设备添加成功，但设备扩展参数获取失败！"] = " device is added successfully, but its extension parameter fails to be obtained.";
catalog["设备连接成功，但无数据返回，添加设备失败！"] = "The device is connected successfully, but there is no data returned, indicating the device fails to be added.";
catalog["设备连接失败(错误码："] = "The device fails to be connected (error code: ";
catalog[")，无法添加该设备！"] = "), so it cannot be added.";
catalog["设备连接失败(原因："] = "The device fails to be connected (cause:";
catalog["修改设备IP地址"] = "Modify Device IP Address";
catalog["原IP地址"] = "Original IP address";
catalog["新IP地址"] = "New IP address";
catalog["网关地址"] = "Gateway address";
catalog["子网掩码"] = "Subnet mask";
catalog["请输入设备通讯密码:"] = "Input a device communication password:";
catalog["新的IP地址不能为空！"] = "The new IP address must not be empty.";
catalog["请输入一个有效的IPv4地址！"] = "Please input a valid IPv4 address.";
catalog["请输入一个有效的网关地址！"] = "Please input a valid gateway address.";
catalog["请输入一个有效的子网掩码！"] = "Please input a valid subnet mask.";
catalog["该IP地址的设备已存在或该IP地址已被使用，不能添加！请重新输入！"] = "There is already a device with this IP address or this IP address has been used, so it cannot be added. Please input another.";
catalog["操作失败！原因："] = "The operation failed! Reason:";
catalog["设备连接成功，但修改IP地址失败！"] = "The device is connected successfully, but the IP address fails to be modified.";
catalog["设备连接失败，故修改IP地址失败！"] = "The device fails to be connected, so the IP address fails to be modified.";
catalog["没有搜索到门禁控制器！"] = "No access control panel is found.";
catalog["获取到错误的设备类型！"] = "Incorrect device type value obtained!";
//in file--D:\trunk\units\adms\mysite\personnel\templates\Department_list.html
catalog["显示部门树"] = "Show department tree";
catalog["隐藏部门树"] = "Hide department tree";
//in file--D:\trunk\units\adms\mysite\personnel\templates\EmpChange_edit.html
catalog["请选择一个调动栏位"] = "Please select a transfer position.";
//in file--D:\trunk\units\adms\mysite\personnel\templates\EmpItemDefine_list.html
catalog["部门花名册"] = "department roll";
catalog["学历构成分析表"] = "education composition analysis";
catalog["人员流动表"] = "personnel turnover report";
catalog["人员卡片清单"] = "personnel card list";
catalog["请选择开始日期和结束日期"] = "Please select start date and end date.";
catalog["开始日期不能大于结束日期"] = "Start date cannot be later than end date.";
//in file--D:\trunk\units\adms\mysite\personnel\templates\Employee_edit.html
catalog["图片格式无效!"] = "Invalid picture format";
catalog["人员编号必须为数字"] = "Personnel No. must be numeric.";
catalog["请输入有效的E_mail!"]="Please enter a valid E_mail!";
catalog["身份证号码不正确"] = "Wrong ID card No.";
catalog["没有可选的门禁权限组！"] = "No available access level .";
catalog["指纹模板错误，请立即联系开发人员！"] = "Fingerprint template error,please contact us as soon as possible!";
catalog["指纹模板错误，请重新登记！"] = "Fingerprint template error,please register the fingerprint again!";

catalog["修改密码"] = "Modify Password";
catalog["旧密码："] = "Old Password:";
catalog["新密码："] = "New Password:";
catalog["确认密码："] = "Confirm Password:";
catalog["最大6位整数"] ="max 6-digit integer";

//in file--D:\trunk\units\adms\mysite\personnel\templates\Employee_list.html
//in file--D:\trunk\units\adms\mysite\personnel\templates\Employee_opform_OpAddLevelToEmp.html
//in file--D:\trunk\units\adms\mysite\personnel\templates\IssueCard_opform_OpBatchIssueCard.html
catalog["每次发卡数量不能超过100"] = "No more than 100 cards can be issued at a time.";
catalog["起始编号长度不能超过"] = "The start No. length cannot exceed ";
catalog["位"] = " digits.";
catalog["结束编号长度不能超过"] = "The end No. length must not exceed";
catalog["起始人员编号与结束人员编号的长度位数不同！"] = "The start No. and end No. are different in length.";
//in file--D:\trunk\units\adms\mysite\personnel\templates\LeaveLog_list.html
//in file--D:\trunk\units\adms\mysite\worktable\templates\worktable_common_monitor.html
catalog["点击查看消息详情"] = "Click to view message detail";
catalog["删除该消息"] = "Delete this message";
catalog["公告详情"] = "Notice Details";
//in file--D:\trunk\units\adms\mysite\worktable\templates\worktable_common_opt.html
catalog["保存成功!"] = "Saved Successfully";
catalog["人员选择:"] = "Select a Person:";
//in file--D:\trunk\units\adms\mysite\worktable\templates\worktable_common_search.html
catalog["人员查询"] = "Personnel Search";
catalog["人员编号"] = "Personnel No.";
catalog["姓名"] = "Name";
catalog["身份证号查询"] = "ID Card No. Search";
catalog["身份证号码"] = "ID Card No.";
catalog["考勤设备查询"] = "attendance device query";
catalog["离职人员查询"] = "Resignation Search";
catalog["考勤原始数据查询"] = "original attendance data query";
catalog["员工调动查询"] = "Transfer Search";
catalog["卡片查询"] = "Card Search";
catalog["卡号"] = "Card No.";
catalog["部门查询"] = "Department Search";
//=============================================
//修改时间2014-10-22
//修改人：xiaohh.xiao@zkeco.com
//修改原因:跟其他页面同步
catalog["部门编号"] = "Department No.";
//=============================================
catalog["部门名称"] = "Department Name";
catalog["补签卡查询"] = "Append Log Search";
catalog["服务器加载数据失败,请重试!"] = "The server fails to load data. Please try again.";
//in file--D:\trunk\units\adms\mysite\media\jslib\calculate.js
catalog["补签卡"] = "append log";
catalog["补请假"] = "append leave";
catalog["新增排班"] = "add schedule";
catalog["临时排班"] = "temporary schedule";
catalog["结束日期不能大于今天"] = "End date must not be later than today.";
catalog["统计只能当月日期，或者天数不能超过开始日期的月份天数！ "] = "Statistics involve only the dates of the month, or the number of days involved cannot exceed the number of the days contained in the month of the start date.";
catalog["统计的时间可能会较长，请耐心等待"] = "Statistics generation may take a little time, please wait";
catalog["请选择人员或部门"] = "Please select a person or department.";
catalog["统计结果详情"] = "statistic result";
catalog["每日考勤统计表"] = "daily statistic table";
catalog["考勤明细表"] = "attendance detail";
catalog["请假明细表"] = "leave detail";
catalog["考勤统计汇总表"] = "statistic summary";
catalog["原始记录表"] = "AC log table";
catalog["补签卡表"] = "append log table";
catalog["请假汇总表"] = "leave summary";
catalog["请选择开始日期或结束日期!"] = "Please select start date or end date.";
catalog["开始日期不能大于结束日期!"] = "Start date cannot be later than end date.";
catalog["最多只能查询31天的数据!"] = "At most 31 days of data can be queried.";
catalog["请在查询结果中选择人员！"] = "Please a person from the query result.";
catalog["取消"] = "Cancel";
catalog["Cancel"] = "Cancel";
catalog["Save and New"]="Save and New";
//in file--D:\trunk\units\adms\mysite\media\jslib\CDrag.js
catalog["展开"] = "Unfold";
catalog["收缩"] = "Fold";
catalog["自定义工作面板"] = "Customize Work Panel";
catalog["锁定"] = "lock";
catalog["解除"] = "unlock";
catalog["常用操作"] = "Common Operation";
catalog["常用查询"] = "Common Query";
catalog["考勤快速上手"] = "Attendance Quick Start";
catalog["门禁快速上手"] = "Access Control Quick Start";
catalog["系统提醒、公告"] = "System Reminder and Notice";
catalog["人力构成分析"] = "Personnel Composition Analysis";
catalog["最近门禁异常事件"] = "Recent Access Control Exception";
catalog["本日出勤率"] = "Attendance Rate of the Day";
catalog["加载中......"] = "loading...";
//in file--D:\trunk\units\adms\mysite\media\jslib\datalist.js
catalog["是否"] = "Yes/No";
catalog["选择所有 {0}(s)"] = "Select all {0}(s)";
catalog["选择 {0}(s): "] = "Select {0}(s):";
catalog["服务器处理数据失败，请重试！"] = "The server fails to process data. Please try again!";
catalog["新建相关数据"] = "Create related data";
catalog["浏览相关数据"] = "Browse related data";
catalog["添加"] = "Add";
catalog["浏览"] = "Browse";
catalog["编辑"] = "Edit";
catalog["编辑选定记录"] = "edit this row ";
catalog["升序"] = "Ascend";
catalog["降序"] = "Descend";
//in file--D:\trunk\units\adms\mysite\media\jslib\datalistadd.js
catalog["该模型不支持高级查询功能"] = "This model does not support advanced query functions.";
catalog["高级查询"] = "Advanced Query";
catalog["导入"] = "Import";
catalog["请选择一个上传的文件!"] = "Please select a file to upload.";
catalog["标题行号必须是数字!"] = "A title row number must be a numeric.";
catalog["记录行号必须是数字!"] = "An entry row number must be a numeric.";
catalog["请选择xls文件!"] = "Please select an xls file.";
catalog["请选择csv文件或者txt文件!"] = "Please select a csv or txt file.";
catalog["文件标头"] = "file header";
catalog["文件记录"] = "file record";
catalog["表字段"] = "table filed";
catalog["请先上传文件！"] = "Please upload a file first.";
catalog["导出"] = "Export";
catalog["页记录数只能为数字"] = "The quantity of entries in a page can only be a numeric.";
catalog["页码只能为数字"] = "Page number can only be a numeric.";
catalog["记录数只能为数字"] = "The quantity of entries can only be a numeric.";
catalog["用户名"] = "Username";
catalog["动作标志"] = "Action Flag";
catalog["增加"] = "Add";
catalog["修改"] = "Modify";
catalog["删除"] = "Delete";
catalog["其他"] = "Others";
//in file--D:\trunk\units\adms\mysite\media\jslib\electro_map.js
catalog["地图宽度到达上限(1120px)，不能再放大！"] = "Reach the upper limit of the map width(1120px), can not enlarge!";
catalog["地图宽度到达下限(400px)，不能再缩小！"] = "Reach the minimum of the map width(400px), can not reduced!";
catalog["地图高度到达下限(100px)，不能再缩小！"] = "Reach the minimum limit of the map height(100px), can not reduced!";
catalog["门图标的位置（Top或Left）到达下限，请稍作调整后再进行缩小操作！"] = "The location(Top or Left) of the door icon has reached minimum, please make some adjustments and then continue to narrow the map!";

//in file--D:\trunk\units\adms\mysite\media\jslib\importAndExport.js
//in file--D:\trunk\units\adms\mysite\media\jslib\jquery.plus.js
catalog["信息提示"] = "Tips";
//in file--D:\trunk\units\adms\mysite\media\jslib\jquery.plus.js
catalog["日期"] = "date";
//in file--D:\trunk\units\adms\mysite\media\jslib\jquery.zcommon.js
catalog["标签页不能多于6个!"] = "the number of tabs must not exceed 6.";
catalog["按部门查找"] = "Search By Department";
catalog["选择部门下所有人员"] = "Select All Personnel In The Department";
catalog["(该部门下面的人员已经全部选择!)"] = "(All the personnel under this department have been selected.)";
catalog["按人员编号/姓名查找"] = "Search By Personnel No./Name";
catalog["按照人员编号或姓名查找"] = "Search By Personnel No./Name";
catalog["查询"] = "query";
catalog["请选择部门"] = "select a department";
catalog["该部门下面的人员已经全部选择!"] = "All the personnel under this department have been selected.";
catalog["打开选人框"] = "open the selection box";
catalog["收起"] = "Close";
catalog["已选择人员"] = "Selected Personnel ";
catalog["清除"] = "Clear";
catalog["编辑还未完成，已临时保存，是否取消临时保存?"] = "The editing is not completed yet, and is saved temporarily. Do you want to cancel temporary saving?";
catalog["恢复"] = "Restore";
catalog["会话已经过期或者权限不够,请重新登入!"] = "The session has expired or your right is limited. Please log in again.";
//in file--D:\trunk\units\adms\mysite\media\jslib\jquery.zgrid.js
catalog["没有选择要操作的对象"] = "No object is selected for operation";
catalog["进行该操作只能选择一个对象"] = "Only one object can be selected for this operation.";
catalog["相关操作"] = "Related Operation";
catalog["共"] = "Total";
catalog["记录"] = "Records";
catalog["页"] = "Page";
catalog["首页"] = "First";
catalog["前一页"] = "Previous";
catalog["后一页"] = "Next";
catalog["最后一页"] = "Last";
catalog["跳转到"] = "Go";
catalog["选择全部"] = "All";
//in file--D:\trunk\units\adms\mysite\media\jslib\widgets.js
catalog["January February March April May June July August September October November December"] = "January February March April May June July August September October November December";
catalog["S M T W T F S"] = "S M T W T F S";
//---------------------------------------------------------
catalog["记录条数不能超过10000"] = "the max 10000";
catalog["请输入大于0的数字"] = "Please enter a number greater than 0";
catalog["当天存在员工排班时"] = "had schedule in current day";

catalog["暂无提醒及公告信息"] = "No reminder and notice";
catalog["关于"] = "About ";
catalog["版本号"] = "Version";
catalog["本系统建议使用浏览器"] = "Recommended browsers";
catalog["显示器分辨率"] = "Monitor resolution";
catalog["及以上像素"] = "pixels and above";
catalog["软件运行环境"] = "Required OS";
catalog["系统默认"] = "Default";

catalog["photo"] = "Photo";
catalog["table"] = "Table";

catalog["此卡已添加！"] = "This card has been added!";
catalog["卡号不正确！"] = "The card No. is incorrect!";
catalog["请输入要添加的卡号！"] = "Please input the card No.!";
catalog["请选择刷卡位置！"] = "Please select the position of swiping card!";
catalog["请选择人员！"] = "Select a person!";
catalog["table"] = "Table";
catalog["table"] = "Table";
catalog["首字符不能为空!"]="The first character can not be empty!";
catalog["密码长度必须大于4位!"]="Password length must be greater than 4！";

catalog["当前列表中没有卡可供分配！"] = "There are no card can be assigned in the current list!";
catalog["当前列表中没有人员需要分配！"] = "There are no person need to assign card in the current list!";
catalog["没有已分配人员！"] = "There was no person that has been assgined!";
catalog["请先点击停止读取！"] = "Please stop to read the card No. first!";
catalog["请选择需要分配的人员！"] = "Please select the person who need to assign card!";

catalog["请选择一个介于1到223之间的数值！"] = "Please specify a value between 1 and 223!";
catalog["备份路径不存在，是否自动创建？"] = "The backup path does not exist,create it automatically?";
catalog["处理中"] = "Processing"
catalog["是"] = "Yes"
catalog["否"] = "No"
//------------------------------------------------------------------------
//in file--D:\trunk\units\adms\mysite\media\jslib\worktable.js
catalog["已登记指纹"] = "Registered Fingerprint:"
//人员判断哪里 验证 输入不合法
catalog["不合法"] = "Illegal";

catalog["通讯密码"] = "Communication Password";

catalog["登记指纹功能只支持IE浏览器"] = "The function only supports IE brower.";

catalog["请安装指纹仪驱动"] = "Please install Fingerprint Reader Driver.";

catalog["解析xml文件出错"] = "Loading xml error!";

catalog["该通道已达最大访问量！"] = "The visitor number of the channel has reached the maximum value!";

catalog["当前没有可用的角色,请先添加角色"] = "No available role to choose now，please create one or more roles first!";

catalog["当前设备IP地址和服务器不在同一网段，请先将其调整到一个网段，再尝试添加！"] = "The device and server are in different network segment,please adjust them to be the same network segment and try again!";

catalog["数据库将备份到:"]="The database will be backed up to:";


catalog["所选的部门总数不能大于2000"]="Selected departments can not exceed 2000 total";


catalog["当前位置：梯控系统->梯控时间段->增加"]="Current Window: Elevator Access Control System -> Elevator Access Time Zones->Add"

catalog["当前位置"]="Current Window";

catalog["当前位置：梯控系统->梯控权限组->增加"]="Current Window: Elevator Access Control System -> Elevator Access Level->Add"
catalog["没有可选的梯控权限组！"] = "No available elevator level .";
catalog["楼层编号:"] = "Floor No.:";
catalog["楼层名称:"] = "Floor Name:";
catalog["楼层有效时间段:"] = "Floor Active Time Zone:";
catalog["楼层常开时间段:"] = "Floor Passage Mode Time Zone:";
catalog["继电器驱动时长"] = "lock open duration:";
catalog["将该设置应用到当前所有楼层:"] = "Apply this settings to all the floors of current elevator access control panel:";
catalog["必须设定楼层有效时间段才能启用该楼层。<br>将当前的设置信息应用于其他楼层，这里的当前楼层指的是当前电梯控制器控制的所有楼层。"] = "";
catalog["当前位置：梯控系统->楼层设置->详情"] = "Current Window: Elevator Access Control System -> Floor Setting->Detail";

catalog["比对验证中，请稍等!"] = "Verifying, please wait!";
catalog["验证失败，请重试!"] = "Failed! Please try again!";
catalog["10.0指纹算法许可失败!"] = "The fingerprint algorithm 10.0 license verifying failed!";
catalog["验证通过，登录系统!"] = "Verified, logging in the system!";
catalog["获取指纹失败，请重试!"] = "Failed to obtain fingerprint, please try again!";
catalog["所选的部门总数不能大于2000"]="Selected departments must not exceed 2000 total";

catalog["操作成功！"] = "Operation successful!";
catalog["操作失败！"] = "The operation failed!";
catalog["服务器处理数据失败，请重试！错误码："] = "The server fails to process data. Please try again! Error code:";
catalog["重连间隔时间必须为整数！"] = "The reconnection inverval must be a numeric!";
catalog["设置成功，重启服务后生效！"]="Set successfully, the settings will take effect after rebooting the software service or the operating system";
catalog["设置成功！"] = "Set successfully!";
catalog["保存参数成功！"] = "Guardado correctamente!";
catalog["获取记录时间点不能为空！"] = "The time of obtaining new entries must not be empty!";
catalog["一体机，继续添加？"] = "access control device. Continue to add?";
catalog["用户注册失败，请检查设备配置"] = "Failed to register a user, please check the device configuration";
catalog["目前该功能仅支持IE系列及IE内核的浏览器，请更换！"] = "This function only supportS IE seris browsers currently!";
catalog["请选择视频设备！"] = "Please choose a device!";
catalog["控件初始化失败，请确定视频设备类型是否选择正确或重装控件！"] = "Failed to initialize ocx, please make sure the device type is correct or reinstall ocx!";
catalog["预览失败"] = "Failed to preview";
catalog["条人员编号没有记录"] = "item of Staff Numbers have no record";
catalog["是否继续?"] = "Continue?";
catalog["请选择上传文件!"] = "Please choose files to upload!";
catalog["导入人员编号文件"] = "Import staff Numbers files";
catalog["上传文件类型错误,必须为以下文件类型：xls/txt/csv"] = "Upload file types error, must be one of the following file types: XLS/TXT/CSV";

//========================================================
//修改时间：2014-10-19
//修改人：xiaohh.xiao@zkteco.com
//修改原因：增加页面的英文翻译
//========================================================
//------------------------------------------------------------------------
//in file--D:\trunk\units\adms\mysite\media\jslib\jquery.zcommom.js
catalog["撤销选择"]="Undo";
catalog["包含下级"]="Include Subordinate";
catalog["包含下级 personnel__Area"]="Include Subordinate Areas";
catalog["包含下级 personnel__Department"]="Include Subordinate Department";
catalog["选择全部"] = "Select All";
catalog["全选取消"] = "Deselect All";

//------------------------------------------------------------------------
//in file--D:\trunk\units\adms\mysite\media\jslib\pos_ic.js
catalog["当前操作只支持IE浏览器"]="Current operation only supports IE ​​browser";
catalog["请连接发卡器"]="Connect card dispenser";

//------------------------------------------------------------------------
//in file--#: .\iclock\models\Device_edit.html

catalog["设备序列号必须为数字"]="Device serial No. must be numeric";
catalog["请选择设备所属餐厅"]="Please select the restaurant the device belongs to";
catalog["定值金额不能为空"]="Setting the Amount must not be empty";
catalog["定值金额格式不正确"]="Reference Amount is not formatted correctly";
catalog["分段定值不能为空"]="Sectional given value must not be empty";
catalog["最大限额不能为空"]="The maximum limit must not be empty";
catalog["优惠比例请输入0-99之间整数"]="Preferential proportion Please enter an integer beteen 0-99";
catalog["定值金额不能大于最大限额"]="Amount must not be greater than the maximum setpoint limit";
catalog["最大限额不能为零"]="The maximum limit must not be zero";
catalog["请选择消费模式"]="Please select Pos Mode";
catalog["时价不能为空"]="Current price must not be empty";
catalog["时长取整不能为空"]="Rounding Duration must not be empty";
catalog["用户名不能为空"]="User name can not be empty";
catalog["服务器处理数据失败，请重试！错误码：-615"]="Server processing data failed, please try again! Error Code: -615";
catalog["消费模式修改后请重新启动消费机！"]="Please restart the machine after consumer Pos mode modification!";
catalog["正确"]="Correct";
catalog["错误"]="Error";
catalog["密码必须一致"]="The passwords must be identical.";

//：.\att\templates\app_page_checkinout.html
catalog["单击记录查看考勤照片"] = "Click records to view attendance Photo";
catalog["选择考勤记录文件"] = "Select Records File";
catalog["上传"] = "Upload";
catalog["上传U盘考勤记录"] = "U Disk Import";
catalog["选择设备"]="Select Device";
catalog["考勤照片"]="Attendance Photo";
catalog["请选择文件!"]="Please select a file!";
catalog["请选择设备!"]="Please select the device!";
catalog["选择需要导入的文件"]="Select the file you want to import";

//：.\media\jslib\CDrag.js
catalog["加班单审核"]="Overtime Audit";
catalog["请假单审核"]="Leave Audit";
catalog["补签卡审核"]="Retroactive Audit";

//：.\templates\flex_base_log.html

catalog["用户"]="User";
catalog["动作时间"]="Action Time";
catalog["对象类型"]="Object Type";
catalog["对象描述"]="Object Description";
catalog["动作标识"]="Action Identification";
catalog["改变消息"]="Change Message";

//: .\media\jslib\m.gridutils.js

catalog["明细详情"]="Details";

//: .\media\jslib\change_pwd_self.js
catalog["密码修改"] ="Modify Password ";
catalog["原 密 码:"]="Old Password:";
catalog["新 密 码:"]="New Password:";
catalog["再次输入:"]="Confirm New Password:";
catalog["新密码，两次输入不一致"]="Two new passwords are not identical";
catalog["保存成功"]="Saved Successfully";
//: .\media\flexigrid\flex_base_operation.js
catalog["服务器出错!"]="Server Error";

catalog["上传文件类型错误,必须为以下文件类型：xls/txt/csv"] = "Upload file types error, must be one of the following file types: XLS/TXT/CSV";

//：.\att\templates\app_page_checkinout.html
catalog["单击记录查看考勤照片"] = "Click records to view attendance Photo";
catalog["选择设备:"] = "Select deveice:";
catalog["选择考勤记录文件:"] = "Select records file:";
catalog["上传"] = "Upload";
catalog["上传U盘考勤记录"] = "U Disk Import";
//========================================================================
//: .\pos\templates\PosParam_list.html
catalog["第15扇区"] = "The fifteenth sector";

//: .\pos\templates\HandConsume_edit.html
catalog["消费时间不能大于当前时间"] = "Spending time must not be greater than the current time";

//: .\pos\templates\ICConsumerList_list.py
catalog["键值消费明细"] = "KeyValue consumer details";
catalog["商品消费明细"] = "Merchandise consumer details";
catalog["计时消费明细"]="Timing consumer details"

//: .\pos\templates\Pos_Dininghall.py
catalog["日志记录"] = "Log";

//: .\iclock\templates\Device_opform_OpIcDeviceDataCheck.html
catalog["开始时间不能大于当前时间"] = "Start time must not be greater than the current time";

//: .\media\jslib\pos_ic.js
catalog["卡号不一致,操作失败！"] = "Card inconsistent operation failed!";
catalog["主备扇区数据不一致，该卡片需要在消费机上刷一次后，才能正常使用"] = "The primary and secondary sector data inconsistencies, the card needs to brush after a consumer machine to use normally";
catalog["没有找到IC卡或者卡是否损坏"] = "Did not find the IC card or the card is damaged";
catalog["扇区密码错误"] = "Sector password error";
catalog["请连接读卡器"] = "Please connect the card reader";
catalog["当前操作只支持IE浏览器"] = "Current operation only supports IE ​​browser";
catalog["当前操作卡片为管理卡，操作失败！"] = "Management Card for the current operation, the operation fails!";
catalog["当前操作卡片为停用卡，操作失败！"] = "Disabled Card for the current operation, the operation fails!";
catalog["当前操作卡片为挂失卡，操作失败！"] = "Loss Report Card for the current operation, the operation fails!";
catalog["当前操作卡片没有登记卡账号，操作失败！"] = "Current operation card hasn't registered card account, the operation fails!";
catalog["请先挂失卡片，操作失败"] = "Please report the loss of the card, the operation fails";
catalog["当前卡片对应人员已经离职，操作失败"] = "The current card counterparts had left, the operation fails";
catalog["当前操作卡片为挂失卡，不允许操作！"] = "Loss Report Card for the current operation,operation not permitted!";
catalog["当前操作卡片为停用卡，不允许操作！"] = "Disabled Card for the current operation,operation not permitted!";
catalog["当前操作卡片为过期卡，不允许操作！"] = "Expired card for the current operation,operation not permitted!";
catalog["系统出错，操作失败！"] = "System error, the operation fails!";
catalog["当前操作卡片的物理卡号跟系统账户对应物理卡号不一致，存在测试卡篡卡情况！请核实后把测试卡进行初始化卡操作"] = "The current operation of the physical card with the card system corresponding physical card account is inconsistent, there is a test card usurp card case! Please verify that the card is initialized after the test card operation";
catalog["金额不能为负数"] = "The amount must not be negative";
catalog["金额不能为零"] = "The amount must not be 0";
catalog["低于卡类最小余额"] = "Card balance falls below the minimum";
catalog["超出卡类最大余额"] = "Card balances exceed the maximum";
catalog["制卡失败"] = "Card failure";
catalog["当前卡号已经挂失"] = "The current card has been reported loss";
catalog["当前卡号已经停用，请先做无卡退卡操作"] = "The current card has been deactivated, please do no-card back card operations";
catalog["该人员已有正在使用的卡"] = "Card that person already being used";
catalog["当前卡号已登记人员跟实际发卡人员不一致，请核对后再发卡"] = "The current card issuers is not consistent with the actual person with card issued, please check before issuing";
catalog["当前卡号已被使用，如需继续使用该卡，请先退卡！"] = "The current card is already in use, need to continue to use the card, please return the card first!";
catalog["卡账号已使用，请刷新当前页面！"] = "Card account has been used, please refresh this page!";
catalog["当前卡号登记的人员，已经离职！发卡失败！"] = "The current staff card holder has resigned! Issuers fail!";

//============================================
//修改设备序列号翻译出错
//xiaohh.xiao@zkteco.com
//: .\att\tempaltes\att_DeviceDataManage.html
//catalog["设备序列号:"+ret.sn+" "] = "Device SN："+ret.sn+"";
catalog["设备序列号:"] = "Device SN：";
//============================================

//: .\selfservice\tempaltes\transaction_self.html
catalog["登录"] = "Login";
catalog["会话已经超时,请重新登录!"] = "Session has timed out, please login again!";

catalog["请先勾选"] = "Please tick";
//============================================
//增加公用信息英文翻译
//xiaohh.xiao@zkteco.com
//: .\media\jslib\init_base_frame.js
catalog["授权信息"]="Authorized Information";
//===========================================
//in file--D:\trunk\units\adms\mysite\media\jslib\app_page_summary_report.js
catalog["《餐厅消费总次数》= 设备所有刷卡记录汇总（包含了纠错记录）；《餐厅消费总合计》= 餐厅扣款刷卡记录消费汇总（包含了纠错记录）；《计次结算》= 设备计次模式汇总；《纠错合计》= 纠错记录汇总；《扣款消费次数结算》=《设备消费总次数》— 《纠错总次数》- 《计次结算》—《异常消费次数》；《实消费金额结算》=《设备消费总合计》— 《纠错合计》— 《异常消费金额结算》；《系统金额结算》=《实消费金额结算》+《补单合计》；"]="《Total number of consumer》= Equipment all credit card records summary（Contains the error correction record）；《Restaurant total consumption》= Restaurant debit card record consumption summary（Contains the error correction record）；《Total time settlement》= Total time mode device summary；《Total correction》= Correction records summary；《Number of consumer debit settlement》=《Total number of consumer》— 《Total number of error correction》- 《Total time settlement》—《Number of abnormal consumption》；《Actual amount of consumption of settlement》=《Restaurant total consumption》— 《Total correction》— 《Abnormal consumption amount of settlement》；《Amount of the settlement system》=《Actual amount of consumption of settlement》+《Total single supplement》；";
catalog["《设备记录总次数》= 设备所有刷卡记录汇总；《消费总次数》= 设备扣款刷卡记录汇总（包含了纠错记录）；《设备消费总合计》= 设备所有刷卡记录消费汇总（包含了纠错记录）；《计次结算》= 设备计次模式汇总；《纠错合计》= 设备纠错记录汇总；《扣款消费次数结算》=《设备消费总次数》— 《纠错总次数》- 《计次结算》—《异常消费次数》；《实消费金额结算》=《设备消费总合计》— 《纠错合计》— 《异常消费金额结算》；《系统金额结算》=《实消费金额结算》+《补单合计》；"]="《Total number of consumer》= Equipment all credit card records summary；《Equipment total consumption》= Equipment debit card record collection summary（Contains the error correction record）；《Equipment total consumption》= Equipment all credit card records summary（Contains the error correction record）；《Total time settlement》= Total time mode device summary；《Total correction》= Equipment correction records summary；《Number of consumer debit settlement》=《Total number of consumer》— 《Total number of error correction》- 《Total time settlement》—《Number of abnormal consumption》；《Actual amount of consumption of settlement》=《Equipment total consumption》— 《Total correction》— 《Abnormal consumption amount of settlement》；《Amount of the settlement system》=《Actual amount of consumption of settlement》+《Total single supplement》；";
catalog["《餐别消费总次数》= 设备所有刷卡记录汇总（包含了纠错记录）；《餐别消费总合计》= 餐别扣款刷卡记录消费汇总（包含了纠错记录）；《计次结算》= 设备计次模式汇总；《纠错合计》= 纠错记录汇总；《扣款消费次数结算》=《餐别消费总次数》— 《纠错总次数》- 《计次结算》—《异常消费次数》；《实消费金额结算》=《餐别消费总合计》— 《纠错合计》— 《异常消费金额结算》；《系统金额结算》=《实消费金额结算》+《补单合计》；《其他》：表示当次消费时间没有对应餐别的集合"]="《Total number of consumer》= Equipment all credit card records summary（Contains the error correction record）；《Dining total consumption》= Dining debit card record collection summary（Contains the error correction record）；《Total time settlement》= Total time mode device summary；《Total correction》= Correction records summary；《Number of consumer debit settlement》=《Total number of consumer》— 《Total number of error correction》- 《Total time settlement》—《Number of abnormal consumption》；《Actual amount of consumption of settlement》=《Dining total consumption》— 《Total correction》— 《Abnormal consumption amount of settlement》；《Amount of the settlement system》=《Actual amount of consumption of settlement》+《Total single supplement》；《Other》：Means that when times spending time there is no corresponding set of dining";
catalog["汇总列名解释:"]="Summary listing explain:";

//in file--D:\trunk\units\adms\mysite\media\jslib\flexigrid.pack.js
catalog["上一页"] = "Previous";
catalog["下一页"] = "Next";
catalog["尾页"] = "Last";
catalog["刷新"] = "Refresh";

catalog["显示第 {from} 条到 {to} 条,共 {total} 条数据"] = "Show {from} To {to} ,Total {total} Records";
catalog["正在处理,请稍候 ..."] = "Processing. Please wait...";
catalog["没有数据存在!"] = "No records";

//in file--D:\trunk\units\adms\mysite\media\jslib\app_page_consumer_report.js
catalog["报表解释:"] = "Report interpretation：";
catalog["该报表记录的是消费设备上来的消费记录在系统中找不到对应的卡账号的记录。通常情况下是由于消费设备中的测试记录没有删除才会产生这样的情况！这些记录不会统计到系统账目中去！当前报表只充当异常查询的作用！"] = "The report records that consumer spending up recording equipment can not find the corresponding card account in the system.Under normal circumstances, due to consumer devices in the test record is not deleted will produce such a situation！These records are not statistics to the system accounts to！The current report only acts as the role of abnormal inquiry！";
catalog["消费日期异常解释:"] = "Date of consumption anomaly interpretation：";
catalog["（情况一）：系统使用过程中，设备时间发生错乱，导致员工的消费时间小于发卡日期！这种情况产生的异常记录不会影响账目结算结果。"] = "（Scene one）：System use, the device time occurrence confusion, resulting in employees spending time less than the issuing date！Such situations create unusual record does not affect the result of settlement of accounts。";
catalog["（情况二）：系统正式上线使用前，消费机中存在测试记录！实际消费金额计算公式：消费金额=实消费总额 — 异常合计总额"] = "(Scene two)：Before using the system formally launched, the presence of the test record spending machine！The actual formula for calculating the amount of consumption：Amount of consumption=Actual amount of consumption - Total total anomaly";

//in file--D:\trunk\units\adms\mysite\media\jslib\dwz.datepicker.js
catalog["日"]="Sun";
catalog["一"]="Mon";
catalog["二"]="Tue";
catalog["三"]="Wed";
catalog["四"]="Thur";
catalog["五"]="Fri";
catalog["六"]="Sat";
catalog["当前"]="Ct";
catalog["清空"]="Del";
catalog["一月"]="Jan";
catalog["二月"]="Feb";
catalog["三月"]="Mar";
catalog["四月"]="Apr";
catalog["五月"]="May";
catalog["六月"]="Jun";
catalog["七月"]="Jul";
catalog["八月"]="Aug";
catalog["九月"]="Sep";
catalog["十月"]="Oct";
catalog["十一月"]="Nov";
catalog["十二月"]="Dec";

//in file--\media\wap\mobile_table_vertical.js
catalog["条"]="strip";
catalog["没有数据"] = "No records";

//in file--\media\wap\mobile_edit.js
catalog["请选择日期"]="Select date";
catalog["请选择时间"]="Select time";
catalog["服务器出错！"]="Server error!";
catalog["这个字段是必填项。"]="This field is required.";

//in file--\media\wap\mobile_search.js
catalog["时间跨度不能超过一个月！"]="Time span can not exceed one month!";

//in file--\media\wap\jqm-datebox.mode.datebox.min.js
catalog["设置日期"]="Set date";
catalog["设置时间"]="Set time";
catalog["星期一"]="Mon";
catalog["星期二"]="Tue";
catalog["星期三"]="Wed";
catalog["星期四"]="Thu";
catalog["星期五"]="Fri";
catalog["星期六"]="Sat";
catalog["星期日"]="Sun";

//: .\mysite\pos\templates\pos_CarDataManage.html
catalog["批量发卡"]="Batch Issue Card";
catalog["充值"]="Recharge";
catalog["退款"]="Refund";

//: .\mysite\personnel\templates\Employee_edit.html
catalog["请先选择国家!"]="Please select a country!";
catalog["请先选择省份!"]="Please select province!";
catalog["请先选择部门!"]="Please select the department!";
catalog["点击以展开"]="Expand";
catalog["点击以合并"]="Merge";


//: .\personnel\templates\IssueCard_edit.html

catalog["检测卡片已登记人员"]="Detect the card Registered";
catalog["当前操作卡片已登记过，请重新选择一张新卡！"]="Current operation card has been registered, please re-select a new card!";
catalog["当前操作卡片没有做人员登记或者已经挂失，请选择人员列表！"]="Current operating officer registration card does not do or have to report the loss, please select the employee list!";
catalog["这不是一张空白卡，不能发卡！请先初始化卡！"]="This is not a blank card issuers can not! Please initialize the card!";
catalog["制卡成功"]="Card success";
catalog["制卡失败"]="Card Failure";
catalog["卡信息验证失败"]="Card Info verification failure";
catalog["系统错误，制卡失败"]="System error, Card Failure";
catalog["卡号不一致，制卡失败！"]="Inconsistent card, card failed!"
catalog["当前系统发卡密码为系统默认密码（123456）请到消费参数设置中重新设置密码！"]="The current system of issuing passwords for the system default password (123456) Please consumption parameter settings reset your password!";


//: .\personnel\templates\IssueCard_opform_InitCardPwd.html
catalog["请输入六位数密码！"]="Please enter the six-digit password!";
catalog["初始化成功，请放下一张卡！"]="Initialized successfully, please put down a card!";
catalog["当前系统发卡密码为系统默认密码（123456）请到消费参数设置中重新设置密码！"]="The current system of issuing passwords for the system default password (123456) Please consumption parameter settings reset your password!";
catalog["请放另外一张卡！"]="Please put another card!";
catalog["当前IC卡已经注册过系统消费账号，如需初始化当前IC卡，请执行退卡操作！"]="Current IC card system already registered consumer accounts, To initialize the current IC card, do back card operation!";

//: .\mysite\personnel\templates\IssueCard_opform_OpBatchIssueCard.html
catalog["人员密码必须为整数"]="Personnel password must be an integer";

//: .\mysite\personnel\templates\IssueCard_opform_OpLostNew.html
catalog["换卡成功"]="Replaced Success";
catalog["换卡失败"]="Replaced Fails";
catalog["系统错误，换卡失败"]="System error,Replaced Fails";
catalog["卡号不一致，换卡失败！"]="Card No. is inconsistent,Replaced Fails";

//: .\mysite\personnel\templates\IssueCard_opform_OpRetreatCard.html
catalog["退卡成功"]="RetreatCard Success";
catalog["退卡失败"]="RetreatCard Fails";
catalog["请先退款，退卡失败！"]="Please refund, the refund failed!";
catalog["退卡卡号不一致，退卡失败！"]="Back card No. is inconsistent, back card failed!";
catalog["当前用户卡不是有效卡，请认真核对该卡资料！单击“确定”继续。单击“取消”停止。"]="The current user card is not a valid card, please carefully check the card information! Click 'OK' to continue. Click 'Cancel' to stop.";
catalog["卡上金额超出卡最大金额该卡为异常卡，请核对卡片资料！"]="On the card amount exceeds the maximum amount of the card card card is abnormal, check card information!";
catalog["当前卡片为管理卡或者操作卡，操作失败！"]="The current management card or cards for operating the card, the operation fails!";
catalog["卡号不存在"]="Card No. does not exist";

//: .\mysite\personnel\templates\IssueCard_opform_OPUpdateCardInfo.html

catalog["卡资料修改成功"]="Card Info changes successfully";
catalog["卡资料修改失败，操作已经回滚"]="Card data modification fails, the operation has been rolled back";
catalog["发卡日期不能大于今天"]="Issuing must can not be greater than today";
catalog["卡号不一致，写卡失败！"]="Card inconsistent, write cards failed!";

//: .\mysite\personnel\templates\IssueCard_opform_Reimburse.html
catalog["退款成功"]="Refund success";
catalog["退款失败"]="Refund Fails";
catalog["余额不足！退款失败！"]="Insufficient balance! Refund failed!";
catalog["系统账户余额不足！"]="Insufficient account balances system!";
catalog["退款卡号不一致，退款失败！"]="Refund card inconsistency refund failed!";

//: .\mysite\personnel\templates\IssueCard_opform_Supplement.html
catalog["充值成功"]="Successful recharge";
catalog["充值失败:请检测发卡器是否正常连接,发卡器旁边是否存在其他干扰卡！"]="Recharge failed: please check whether the card issuer is properly connected next to the card issuer if there are other disturbances card!";
catalog["卡上金额超出！充值失败！"]="Exceed the amount on the card! Recharge failed!";
catalog["充值卡号不一致，充值失败！"]="Recharge card inconsistent, recharge failed!";

//: .\mysite\att\templates\grid_checkinout.html
catalog["部门"]="Dept";
catalog["考勤时间"]="Attendance Time";
catalog["考勤区域"]="Attendance Area";
catalog["设备序列号"]="Device SN";

//: .\mysite\personnel\templates\Employee_edit.html
catalog["人员编号不能为0"]="No. can not be zero";
catalog["请输入正确电话号码"]="Please enter the correct phone No.";

//: .\mysite\personnel\templates\Department_opform_SetEmpsDept.html
catalog["请选择新部门!"]="Please select the new department!";

//: .\mysite\personnel\templates\Employee_opform_OpPositionChange.html
//: .\mysite\personnel\templates\Department_opform_SetEmpsDept.html
catalog["请选择部门!"]="select a department";
catalog["请选择职位!"]="select a position";

catalog["分钟后签退记加班"]="minutes later, check-out will be recorded as overtime.";

//: .\mysite\att\templates\att_USER_OF_RUN.html
catalog["单击人员后再查询！"] = "Click a person after inquiry";

//: .\mysite\att\templates\app_page_attreport.html
catalog["考勤计算进度"] = "Attendance calculation schedule";
catalog["已计算人数:"] = "Calculated persons:";
catalog["待计算人数:"] = "To be Calculated:";

//: .\mysite\media\jslib\baseFPRegister.js
catalog["请选择手指."] = "Please select your fingers.";
catalog["未检测到指纹采集器."] = "Fingerprint reader is not detected.";
catalog["按压指纹剩余次数"] = "Press fingerprint remaining number";
catalog["已登记指纹 "] = "Registered Fingerprint ";
catalog["删除当前选中的指纹吗?"] = "Delete the currently selected fingerprint it?";
catalog["成功登记指纹."] = "Successfully registered fingerprint.";
catalog["动态库加载失败."] = "DLL load failed.";
catalog["请不要重复录入指纹."] = "Please do not repeat the input fingerprint.";
catalog["未启动比对服务."] = "The service does not start over.";
catalog["请重按手指."] = "Please press your finger.";
catalog["许可失败."] = "License failed.";
catalog["提示"] = "Tip";
catalog["请安装指纹驱动或启动该服务!"] = "Please install fingerprint drive or start the service!";
catalog["当前浏览器不支持该功能,请升级或更换浏览器."] = "The current browser does not support this feature, upgrade or replace your browser.";

//: .\mysite\media\jslib\jquery.zcommon.js

catalog["您的浏览器版本过低（IE{0}或IE{1}内核），可能会影响您的正常使用，请立即升级到IE11+版本，或使用其他浏览器：Firefox、Chrome！"] ="Your browser version is too low (IE {0} or IE {1} kernel), it may affect your normal use, please upgrade immediately to IE11 + version, or use other browsers: Firefox, Chrome!";

//: .\mysite\media\jslib\userFPLogin.js

catalog["请水平按压手指验证"] = "Please press the finger level verification";
catalog["指纹登录"] = "Fingerprint Logon";
catalog["指纹比对中...."] = "Fingerprint matching in ....";
catalog["指纹登录验证"] = "Fingerprint login authentication";

//: .\mysite\media\jslib\userFPRegister.js
catalog["指纹登记"] = "Fingerprint Registration";
catalog["胁迫指纹"] = "Duress fingerprint";
catalog["加载ZKFinger10失败"] = "Failed to load ZKFinger10";
catalog["连接指纹采集器失败"] = "Connection failure fingerprint scanner";
catalog["与其它人员的指纹进行重复比对"] = "Repeated comparison with other employees fingerprints";

//: .\mysite\media\jslib\baseISSOnline.js
catalog["二代身份证读取成功！"] = "ID card read success!";
catalog["未检测到二代身份证阅读器！"] = "ID card reader is not detected!";
catalog["未读取到身份证，请重新刷卡！"] = "Not read ID, please swipe again!";
catalog["未检测到身份证阅读器！"] = "ID card reader is not detected!";
catalog["二代身份证读取失败！"] = "ID card read failure!";
catalog["成功"] = "Success";
catalog["端口打开失败"] = "Port open failed";
catalog["数据传输超时"] = "Data transmission timeout";
catalog["没有找到卡"] = "No card";
catalog["读卡操作失败"] = "Reader operation failed";
catalog["自检失败"] = "The test fails";
catalog["其他错误"] = "Other error";
catalog["相片解码失败"] = "Photo decoding failure";
catalog["超时"] = "Time out";

//: .\mysite\att\templates\att_DeviceUSERManage.html
catalog["为区域添加人员"]="Add Personnel";

//: .\mysite\media\jslib\m.gridutils.js
catalog["导出pdf"]="Export PDF";
catalog["导出csv"]="Export CVS";
catalog["导出txt"]="Export TXT";

//: .\mysite\templates\flex_base_audit.html
//: .\mysite\templates\flex_base_edit.html
catalog["请选择转交审批人!"]="Please select transmit approver！";

//: .\mysite\media\jslib\init_base_frame.js
catalog["注销"]="Logout";

//: .\mysite\templates\flex_export.html
catalog["选择样式"]="Select Style";

catalog["温馨提示"]="Tips";
catalog["操作用户:"]="Operation User:";
catalog["统计总人数:"]="Total number:";
catalog["开始时间:"]="Starting Time:";
catalog["结束时间:"]="End Time:";
catalog["当前考勤计算已经有人在统计,请稍后再做统计！"]="It has been calculated in the current attendance statistics, please wait statistics do.";
catalog["人员编号必须为数字或字母"]="Personnel numbers only for numbers or letters";

catalog["邮箱地址格式不正确"]="The E-mail address format is wrong";

catalog["上传的图片格式不正确，仅支持jpg格式图片，请重新选择！"]="upload picture format is not correct, only support JPG format, please select again.";
catalog["上传的图片格式不正确，请重新选择！"]="upload picture format is not correct, please select again.";

catalog["本日考勤时间点"]="Punch Time of Today"
catalog["时"]="Hour"
catalog["分"]="Minute"
catalog["工作狂人"]="Workaholics"
catalog["本日考勤分段统计"]="Punch Segment Statistics of Today"
catalog["本月异常统计"]="Exception Statistics of This Month"
catalog["上月异常统计"]="Exception Statistics of Last Month"
catalog["迟到"]="Late"
catalog["早退"]="Early Leave"
catalog["旷工"]="Absent"
catalog["正常"]="Normal"
catalog["昨日无考勤人员"]="No Record of Yesterday"
