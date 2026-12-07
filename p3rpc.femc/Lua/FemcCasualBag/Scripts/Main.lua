local _ModActor = nil

print("Femc Casual Bag Lua Start")


RegisterCustomEvent("FemcPurseLuaStartNya", function (ModActor)
    if ModActor:get() ~= nil and ModActor:get():IsValid() then
        _ModActor = ModActor:get()
        print("Femc Purse Modactor Gottenn nya")
    end
end)


NotifyOnNewObject("/Script/xrd777.AtlEvtLevelSequenceActor", function(SequenceActor)
	ExecuteWithDelay(50,function()
	_ModActor:AtlusEventGrabNya(SequenceActor)
	print(SequenceActor)
end)
end)





