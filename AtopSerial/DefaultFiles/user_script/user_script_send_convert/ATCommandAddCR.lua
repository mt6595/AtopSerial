--AT command automatically adds carriage return
if uartData:sub(1,2) == "AT" and uartData:sub(-1) ~= "\r" then
	return uartData.."\r"
end
return uartData