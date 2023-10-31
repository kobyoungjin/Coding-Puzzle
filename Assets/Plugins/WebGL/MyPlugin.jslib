var MyPlugin = {
    SendUrl: function()
    {
        window.Module.SendMessage('UI', 'loadRobot', "/3dbot_portal/TemplateData/BotInfo.json");
        window.Module.SendMessage('Level', 'setLevelWithTransition', "/TemplateData/Stage1.json");
    },
    SendRobotUrl: function()
    {
        window.Module.SendMessage('UI', 'loadRobot', "/3dbot_portal/TemplateData/BotInfo.json");
    },
    SendCommandUrl : function()
    {
        window.Module.SendMessage('UI', 'inputCommand', "/3dbot_portal/TemplateData/command.json");
    },
    notify: function()
    {
	if (window.Module.OnMissionComplete == null) return;

        window.Module.OnMissionComplete();
    },
    CustomCompleteNotify: function(name, data)
    {
      if (window.Module.OnCustomizingComplete == null) return;

        window.Module.OnCustomizingComplete( Pointer_stringify(name), Pointer_stringify(data) );
    }
};

mergeInto(LibraryManager.library, MyPlugin);