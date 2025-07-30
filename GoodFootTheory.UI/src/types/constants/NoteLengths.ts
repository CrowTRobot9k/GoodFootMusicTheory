export enum NoteLength {
  Whole = 'Whole',
  Half = 'Half',
  Quarter = 'Quarter',
  Eighth = 'Eighth',
  Sixteenth = 'Sixteenth',
}

export const NoteLengthValues: Record<NoteLength, number> = {
  [NoteLength.Whole]: 1,
  [NoteLength.Half]: 2,
  [NoteLength.Quarter]: 4,
  [NoteLength.Eighth]: 8,
  [NoteLength.Sixteenth]: 16
};
