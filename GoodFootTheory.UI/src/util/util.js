export function distinct(value, index, self) {
  return self.indexOf(value) === index;
}

export function distinctBy(array, keys) {
  var groupedResults = groupBy(array, keys);

  var distinctResults = []
  for (var gr in groupedResults) {
    distinctResults.push(groupedResults[gr][0]);
  }
  return distinctResults;

}

export function getPropValues(obj)
{
  var values = [];
  for (const key in obj) {
    if (Object.prototype.hasOwnProperty.call(obj, key)) { 
      let value = obj[key];
      values.push(value);
    }
  }

  return values;
}

