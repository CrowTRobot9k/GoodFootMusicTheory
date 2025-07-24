export function distinct(value, index, self) {
  return self.indexOf(value) === index;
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

