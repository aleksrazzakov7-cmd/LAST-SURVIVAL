@tool
extends EditorPlugin

func _enter_tree() -> void:
	var settings := EditorInterface.get_editor_settings()
	var java_home := OS.get_environment("JAVA_HOME")
	var android_home := OS.get_environment("ANDROID_HOME")
	if java_home.is_empty():
		java_home = OS.get_environment("JAVA_HOME_17_X64")
	if not java_home.is_empty():
		settings.set_setting("export/android/java_sdk_path", java_home)
	if not android_home.is_empty():
		settings.set_setting("export/android/android_sdk_path", android_home)
	settings.save()
	print("CI Android SDK paths configured: Java=", java_home, " Android=", android_home)
