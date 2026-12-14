---
description: "Recipes for driving Intent Architect's own window and settings, not a designer's model. Use for 'theme', 'zoom', 'MCP servers', 'open a tab or panel' or 'take a screenshot of Intent'."
short-description: Recipes for driving Intent Architect's window and settings with run_intent_query / run_intent_script.
intent-updates: automatic
requiredTools:
  - run_intent_query
  - run_intent_script
group: Documents, preview and tasks
---

# Intent scripting recipes

Two tools drive Intent Architect itself: `run_intent_query` reads, `run_intent_script` changes. Both run JavaScript with an `intent` object; every Method returns a Promise, so `await` it and `return` what you want back.

- **Not for models.** Elements, associations and stereotypes change with `run_designer_script`.
- **Don't guess; ask the API.** `intent.help()` lists the Areas, `intent.help('tabs')` an Area's Methods. Help and `intent.context()` are free: call them first when unsure.
- **A Changing Method returns the state it left**, so you rarely need a second read.
- **Errors teach.** A wrong name or value fails naming the nearest right ones; fix the call from the message.
- **One script per task.** Put the whole job in one script rather than one call per step.

## Settings

```js
// user Settings: run_intent_script
await intent.settings.set('appearance.theme', 'dark');       // 'light' | 'dark' | 'system'
await intent.settings.set('appearance.zoom', 1.1);           // 110%
// read: run_intent_query
return (await intent.settings.get('appearance.theme')).value;
return await intent.settings.list();                         // every key, type, value and allowed values
```

An **Application's** settings take its name as the last argument (`'application'` works when the Solution has only one):

```js
const s = await intent.settings.list('MyApp');              // find the key, e.g. 'Database Settings.Database Provider'
await intent.settings.set('Database Settings.Database Provider', 'postgresql', 'MyApp');
```

**MCP servers** are the `mcp.servers` Setting, a list. Add to it rather than replacing it; the person approves the change.

```js
const servers = (await intent.settings.get('mcp.servers')).value ?? [];
await intent.settings.set('mcp.servers', [...servers, { name: 'everything', transport: 'stdio', command: 'npx', args: ['-y', '@modelcontextprotocol/server-everything'] }]);
```

## Tabs

```js
await intent.tabs.list();                                                     // { id, kind, title, active, dirty }
await intent.tabs.open('designer', { application: 'MyApp', designer: 'Domain' });
await intent.tabs.open('file', { path: 'src/Api/Controllers/OrdersController.cs', line: 40 });
await intent.tabs.open('preview', 'http://localhost:5000');                   // one-field kinds take a plain string
for (const t of await intent.tabs.list()) if (t.kind === 'file' && !t.dirty) await intent.tabs.close(t.id);
```

A Tab with unsaved changes is never closed. Opening a target that already has a Tab makes that Tab active instead of opening another.

## Panels

```js
await intent.panels.list();                    // names and which are open
await intent.panels.open('source-control');    // the Git panel; also 'specs', 'solution-explorer', 'search', ...
```

## Screenshots

```js
await intent.screenshot();                     // the active Tab
await intent.screenshot(tab.id);               // a Tab (the Tab object itself works too)
await intent.screenshot('specs');              // an open Panel
await intent.screenshot('window');             // the whole window
```

The picture comes back attached to the result. Nothing is shown to or focused for the person.

## Modules, applications, architectures

```js
const apps = await intent.applications.list();          // names and designers
await intent.modules.installed('MyApp');
await intent.modules.updates('MyApp');                  // installed modules with a newer version
await intent.modules.search('Intent.EntityFrameworkCore');
```

Installing and uninstalling modules aren't Intent Script Methods; use their own tools.

## Work Items

```js
await intent.workItems.create({ title: 'Fix login' });
await intent.workItems.list('In Progress');
await intent.workItems.update(id, { status: 'Done' });
```

## Preview and chats

```js
await intent.preview.outline();     // the open preview's page outline
await intent.preview.console();     // its console output
await intent.chats.list();          // chats this chat started; only inside an Intent chat
```
