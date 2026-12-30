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
import { _ as o, __tla as __tla_0 } from "./form.vue_vue_type_script_setup_true_lang-C7iv8ehc.js";
import { __tla as __tla_1 } from "./index-CgKz9MIP.js";
import { __tla as __tla_2 } from "./index-Bqxtq-O1.js";
import { __tla as __tla_3 } from "./index-98KkCsm4.js";
import { __tla as __tla_4 } from "./hooks-DiD-x0J6.js";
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
  })()
]).then(() => __async(void 0, null, function* () {
}));
export {
  __tla,
  o as default
};
