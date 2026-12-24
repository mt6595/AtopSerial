--MessageBox demo
sys.taskInit(function ()
	apiMessageBox("MessageBox Test")
	apiMessageBox("MessageBox Test", "Info")
	local ok = apiMessageBox("Are you sure you want to delete it?", "Info", true)
	if ok == true then
		apiMessageBox("Deletion Completed!", "Info")
	else
		apiMessageBox("Cancelled the deletion!", "Info")
	end
end)