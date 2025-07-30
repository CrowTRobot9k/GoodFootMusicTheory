import type { MusicNote } from "./MusicNote";

export interface FretNote extends MusicNote{
  str: number; 
  fret: number;

}   
