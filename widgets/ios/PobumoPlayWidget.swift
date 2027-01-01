// Opt-in WidgetKit extension only; never compile into UnityFramework or main app.
import SwiftUI
import WidgetKit

private struct PlayEntry: TimelineEntry {
    let date: Date
}

private struct PlayProvider: TimelineProvider {
    func placeholder(in context: Context) -> PlayEntry { PlayEntry(date: .now) }

    func getSnapshot(in context: Context, completion: @escaping (PlayEntry) -> Void) {
        completion(PlayEntry(date: .now))
    }

    func getTimeline(in context: Context, completion: @escaping (Timeline<PlayEntry>) -> Void) {
        completion(Timeline(entries: [PlayEntry(date: .now)], policy: .never))
    }
}

private struct PlayCard: View {
    var entry: PlayEntry
    private let background = Color(red: 13/255, green: 7/255, blue: 32/255)
    private let foreground = Color(red: 255/255, green: 231/255, blue: 171/255)

    private var card: some View {
        VStack(alignment: .leading, spacing: 8) {
            Image(systemName: "play.fill")
                .font(.title2.weight(.semibold))
                .widgetAccentable()
                .accessibilityHidden(true)
            Text("Open POBUMO")
                .font(.headline)
                .fixedSize(horizontal: false, vertical: true)
        }
        .foregroundColor(foreground)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .leading)
        .accessibilityElement(children: .combine)
    }

    var body: some View {
        if #available(iOS 17.0, *) {
            card.containerBackground(background, for: .widget)
        } else {
            card.padding(12).background(background)
        }
    }
}

@main
struct PobumoPlayWidget: Widget {
    var body: some WidgetConfiguration {
        StaticConfiguration(kind: "PobumoPlayWidget", provider: PlayProvider()) { entry in
            PlayCard(entry: entry)
        }
        .configurationDisplayName(Text("Open POBUMO"))
        .description(Text("Open the game."))
        .supportedFamilies([.systemSmall])
        // No deep link, App Intent or shared state. WidgetKit's normal tap opens
        // the containing app; actual Unity launch/resume is a native QA gate.
    }
}
