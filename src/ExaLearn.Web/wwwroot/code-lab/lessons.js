// Public built-in course, also embedded in the web app for family lesson placement.
const response = await fetch(new URL("./lessons.json", import.meta.url));
if (!response.ok) throw new Error("The Python lessons could not load.");
export const lessons = await response.json();
