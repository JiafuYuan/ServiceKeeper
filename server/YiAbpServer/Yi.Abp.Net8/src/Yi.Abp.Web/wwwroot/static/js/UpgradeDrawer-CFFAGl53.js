var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { _ as o, __tla as __tla_0 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-Bjq7uLlU.js";
import { __tla as __tla_1 } from "./index-CDYRLFwy.js";
import { __tla as __tla_2 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-D8pxWWky.js";
import { __tla as __tla_3 } from "./config-DrMPLLom.js";
import { __tla as __tla_4 } from "./service-X13EO_ZV.js";
import { __tla as __tla_5 } from "./upgrade-2cQjhmB7.js";
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_5;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
}));
export {
  __tla,
  o as default
};
