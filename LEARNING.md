## Stuff I have learnt as I learn C# and Blazor

### Render Modes in Blazor

**Interactive Server, Interactive WebAssembly and InteractiveAuto**
For apps that implement interactive client side (webassembly or auto) and implement blanket render mode via the Routes component: move layout and navigation files to
.Client folder. i.e. Pages and Layout files need to be moved to Client side. Each will need its own \_Import.razor to manage namespaces.
If setting render mode via Routes, add it to Headoutlet as well [https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0]

**Propagation:**
Render modes propagate down the component hierarchy. Child components inherit the render mode of their parent.
**Hierarchy Restriction:**
A child component cannot switch to a different interactive render mode than its parent.

**General Notes**
I have now decided to not impose a blanket render mode and apply one page wise. Previously, I had applied interactive auto, but there were interactive elements on the home page that wouldn't function properly and/or there would be a lag and a flicker in the UI. Page was first rendered via interactive server and then via wasm. State lost when then switch took place. Since, I haven't implemented any state saving behavior in the app and also because I want faster load times for the start up pages, these pages are now static server rendered. Other pages such as visualization pages, are on interactive webassembly to capitalize on user machines. May reconsider interactive auto (is it even needed?) once state saving has been implemented as these pages collect user data.

**Blazor Render Tree**
Blazor creates its own virtual DOM using a virtual method named BuildRenderTree. It's a shadow representation known as the render tree and is how Blazor interacts with the DOM. No direct interaction. When you run other scripts that either interact with the DOM directly or work with their own copy of the DOM, you might end up with state mismatch on the screen. Only use outside scripts if an object does not interact with Blazor.You can still safely run outside scripts to interact with objects that Blazor knows about provided you follow guidelines (JSinterop and Element reference.)

**Blazor Hot Reload**
Applies changes to a running app without needing to restart server/application. Use dotnet watch to run app with hot reload. Ran into the following error:

```
System.IO.IOException: The configured user limit (128) on the number of inotify instances has been reached, or the per-process limit on the number of open file descriptors has been reached.
```

Linux apparently applies a limit (128) on how many files and directories the system can monitor at a time. dotnet watch or hot reload tracks all project files to inotify and uses up the limit.

Have applied temporary fix to expand systems monitoring capacity

```
sudo sysctl -w fs.inotify.max_user_instances=8192
sudo sysctl -w fs.inotify.max_user_watches=524288
```

Consider Optimizing?

```
For containerized environments (where config won't change for a lifetime of a container) or on build servers, the way to mitigate the issue is to set environment variable

DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false

This allows to continue using Host.CreateDefaultBuilder and prevents the service from creating unnecessary inotify instanced.
```

Found this answer on https://stackoverflow.com/questions/43469400/why-do-i-get-the-configured-user-limit-128-on-the-number-of-inotify-instances. Potentially look into adding Docker eventually and learn that as well? **STRETCH GOAL FOR LATER IMPLEMENT FUCKING RECORDING**
**Blazor Components**
Blazor components are .NET classes that represent a reusable piece of UI. Each component maintains its own state and specifies its own rendering logic, which can include rendering other components. Components specify event handlers for specific user interactions to update the component's state.
After a component handles an event, Blazor renders the component and keeps track of what changed in the rendered output. Components don't render directly to the Document Object Model (DOM). They instead render to an in-memory representation of the DOM called a RenderTree so that Blazor can track the changes. Blazor compares the newly rendered output with the previous output to calculate a UI diff that it then applies efficiently to the DOM.

**Data Structures**
List vs Arrays: Arrays are fixed size while Lists can grow dynamically.
Adjacency lists? Not C# specific but came across this term. Basically just a graph representation with vertices(nodes) and edges(lines connecting these nodes) using List<T>. There are other ways to implement a graph but out of the scope of BFS implementation as of now. Look into Hashsets if there's time and see if they could be better for this use case? So far unsure as this BFS uses sequential integer data but what if data was different? Anyway, in the case of an undirected graph represented using List<T> the number of unique nodes is basically the number of nested rows/list in the data structure and not the total number of elements.

**Syntax specific**
Classes nested inside a component's code block need to be instantiated manually (obv?).
**Inheritance**
So far, I have used direct instantiation by the parent component in the case of where there's a relationship. Otherwise, it can be instantiated in the on parameters set call where the child can build its own class.

**Notes on recording execution trace and playback**
**Snapshot vs Deltas:**
As this is a visual debugger, decide the app should use snapshots or delta. Or both? Been reading on how Github works under the hood as the snapshots and deltas reminded me of VCS. Might make a seperate document for what I have learnt.

**General**
Still getting the hang of syntax, language is more verbose but have made some progress. Have tried minimizing use of AI - trying to read through stackoverflow and blogs like the good old days.

The render mode has been set to interactive auto, however there are some problems with interactivity when the app loads.dark mode toggle has a lag, menu options, buttons all have a lag. Probably because server side rendering while wasm and application are downloaded and cached in the browser? It becomes responsive after a few seconds. interactive client won't speed it up and interactive server won't do much either? This should not be happening.

Lazy Loading will break dependency injection because you can't add services after the root provider has been built, which happens long before the dlls are ever loaded - https://blogs.u2u.be/peter/post/blazor-lazy-loading-and-dependency-injection?utm_source=dlvr.it&utm_medium=twitter

Not using ASP.NET MVC because I am not trying to build another CRUD app. App needs lots of interactivity so cannot have server side rendering (SSR only implemented for basic pages (home, about etc)). Finding people mention blazor and MVC together. What's that about?

## Language Specific

List, Arrays, and Dictionary = Collection Types
Generics = T (Generic Type Parameters)
Records = C# special type to store data - Similar classes but made for data encapsulation. Records are immutable, can compare two objects based on what they contain.

## Bibliography

Blazor Render Tree: https://blazor-university.com/components/render-trees/
Virtual vs Direct DOM manipulation: https://dev.to/lalitkhu/rethinking-the-virtual-dom-a-case-for-direct-dom-manipulation-in-modern-web-development-1nhp
Implementing a binary tree in Blazor: https://ssojet.com/data-structures/implement-binary-tree-in-blazor#setting-up-the-blazor-project-and-basic-node-structure
Rationale for not using external diagramming libraries:
HashSet: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1?view=net-10.0
List<T>: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1?view=net-10.0
Force Directed Graph Drawing: https://en.wikipedia.org/wiki/Force-directed_graph_drawing
https://www.yworks.com/pages/force-directed-graph-layout#examples
https://cs.brown.edu/people/rtamassi/gdhandbook/chapters/force-directed.pdf
https://www.reingold.co/force-directed.pdf
px, rem and em: https://www.joshwcomeau.com/css/surprising-truth-about-pixels-and-accessibility/

Personal Notes: Force Directed Graph Drawing
Code in graph.razor was dumped by google AI. Was looking up how to render graphs with some sort of consistency and accurate edge mapping.
Going through the code. The first pass is extracting nodes and the second one is extracting edges. Edge tracker is preventing duplicate edgekeys. The conditional block to check if an edgekey exists in edge tracker is redundant (I think) as edge tracker is a hashset. Has been removed at this scale there probably isn't much of an improvement in performance but for a bigger graphs computing a hash and checking for duplicates under the hood could affect performance.
