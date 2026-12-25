extends Control

const BG := Color("#11191c")
const PANEL := Color(0.025, 0.035, 0.04, 0.92)
const ACCENT := Color("#c58a43")
var modal: PanelContainer

func _ready() -> void:
	_build_menu()

func _build_menu() -> void:
	var bg := ColorRect.new()
	bg.color = BG
	bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(bg)

	var skyline := Control.new()
	skyline.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(skyline)
	for i in range(20):
		var building := ColorRect.new()
		var w := 35.0 + float((i * 13) % 35)
		var h := 150.0 + float((i * 47) % 300)
		building.color = Color("#202b2e")
		building.position = Vector2(float(i) * 67.0, 570.0 - h)
		building.size = Vector2(w, h)
		skyline.add_child(building)

	var shade := ColorRect.new()
	shade.color = Color(0, 0, 0, 0.32)
	shade.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(shade)

	var title := Label.new()
	title.text = "LAST-SURVIVAL"
	title.position = Vector2(52, 48)
	title.add_theme_font_size_override("font_size", 54)
	title.add_theme_color_override("font_color", Color.WHITE)
	add_child(title)

	var subtitle := Label.new()
	subtitle.text = "SURVIVE  •  BUILD  •  FIGHT"
	subtitle.position = Vector2(58, 112)
	subtitle.add_theme_font_size_override("font_size", 20)
	subtitle.add_theme_color_override("font_color", Color("#c5cbca"))
	add_child(subtitle)

	var soldier := ColorRect.new()
	soldier.color = Color("#080d0f")
	soldier.position = Vector2(520, 190)
	soldier.size = Vector2(190, 480)
	add_child(soldier)

	var nav := _make_panel(Vector2(45, 205), Vector2(270, 430))
	add_child(nav)
	var menu := VBoxContainer.new()
	menu.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	menu.add_theme_constant_override("separation", 13)
	nav.add_child(menu)
	for item in ["ИГРАТЬ", "ПЕРСОНАЖ", "ИНВЕНТАРЬ", "МАГАЗИН", "НАСТРОЙКИ"]:
		var b := _make_button(item)
		b.pressed.connect(_on_menu_pressed.bind(item))
		menu.add_child(b)

	var rewards := _make_panel(Vector2(930, 175), Vector2(305, 455))
	add_child(rewards)
	var reward_box := VBoxContainer.new()
	reward_box.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	reward_box.add_theme_constant_override("separation", 8)
	rewards.add_child(reward_box)
	var reward_title := Label.new()
	reward_title.text = "ЕЖЕДНЕВНЫЕ НАГРАДЫ"
	reward_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	reward_title.add_theme_font_size_override("font_size", 19)
	reward_box.add_child(reward_title)
	for day in range(1, 8):
		var label := Label.new()
		label.text = "ДЕНЬ %d  •  %s" % [day, "РЕДКАЯ КОСМЕТИКА" if day == 7 else "КОСМЕТИКА"]
		label.add_theme_font_size_override("font_size", 15)
		reward_box.add_child(label)
	var claim := _make_button("ЗАБРАТЬ НАГРАДУ")
	claim.pressed.connect(_claim_reward)
	reward_box.add_child(claim)

	var beta := Label.new()
	beta.text = "BETA 0.1  |  SINGLE PLAYER"
	beta.position = Vector2(52, 665)
	beta.add_theme_color_override("font_color", ACCENT)
	add_child(beta)

func _make_panel(pos: Vector2, dimensions: Vector2) -> PanelContainer:
	var panel := PanelContainer.new()
	panel.position = pos
	panel.size = dimensions
	var style := StyleBoxFlat.new()
	style.bg_color = PANEL
	style.border_color = Color("#394346")
	style.set_border_width_all(1)
	style.set_corner_radius_all(4)
	panel.add_theme_stylebox_override("panel", style)
	return panel

func _make_button(caption: String) -> Button:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(0, 58)
	button.add_theme_font_size_override("font_size", 20)
	var normal := StyleBoxFlat.new()
	normal.bg_color = Color("#263236")
	normal.border_color = Color("#596366")
	normal.set_border_width_all(1)
	button.add_theme_stylebox_override("normal", normal)
	var hover := normal.duplicate()
	hover.bg_color = Color("#465052")
	button.add_theme_stylebox_override("hover", hover)
	return button

func _on_menu_pressed(item: String) -> void:
	var messages := {
		"ИГРАТЬ": "Игровой мир и механики выживания появятся на следующем этапе.",
		"ПЕРСОНАЖ": "Настройка внешнего вида и брони будет добавлена позже.",
		"ИНВЕНТАРЬ": "Здесь будут храниться предметы и косметические облики.",
		"МАГАЗИН": "Только косметика. Никаких преимуществ за деньги.",
		"НАСТРОЙКИ": "Графика и управление будут добавлены отдельным этапом."
	}
	_show_message(item, messages[item])

func _claim_reward() -> void:
	var today := Time.get_date_string_from_system(true)
	var last := str(Engine.get_meta("last_claim", ""))
	if last == today:
		_show_message("НАГРАДА", "Сегодняшняя награда уже получена.")
		return
	var streak := int(Engine.get_meta("streak", 0))
	var yesterday := Time.get_date_string_from_unix_time(Time.get_unix_time_from_system() - 86400)
	if last != yesterday:
		streak = 0
	streak = (streak % 7) + 1
	Engine.set_meta("streak", streak)
	Engine.set_meta("last_claim", today)
	_show_message("НАГРАДА ПОЛУЧЕНА", "День %d: демо-косметическая награда." % streak)

func _show_message(caption: String, message: String) -> void:
	if is_instance_valid(modal):
		modal.queue_free()
	modal = _make_panel(Vector2(390, 245), Vector2(500, 220))
	add_child(modal)
	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 14)
	modal.add_child(box)
	var heading := Label.new()
	heading.text = caption
	heading.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	heading.add_theme_font_size_override("font_size", 26)
	box.add_child(heading)
	var body := Label.new()
	body.text = message
	body.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	body.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	box.add_child(body)
	var close := _make_button("ЗАКРЫТЬ")
	close.pressed.connect(func(): modal.queue_free())
	box.add_child(close)
