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
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as x, q as v, r as c, o, c as n, Q as k, R as w, f as t, U as d, b as l, i as g, g as C, S as V, e as b, ad as y, aA as S, a1 as I, a2 as B, _ as N, __tla as __tla_0 } from "./index-CDYRLFwy.js";
let F;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let P, U, q, z, A, D;
  P = (s) => (I("data-v-36bd12eb"), s = s(), B(), s);
  U = P(() => t("h3", {
    class: "my-8"
  }, "\u504F\u597D\u8BBE\u7F6E", -1));
  q = {
    class: "flex items-center"
  };
  z = {
    class: "flex-1"
  };
  A = {
    class: "wp-4"
  };
  D = x({
    name: "Preferences",
    __name: "Preferences",
    setup(s) {
      const i = v([
        {
          title: "\u8D26\u6237\u5BC6\u7801",
          illustrate: "\u5176\u4ED6\u7528\u6237\u7684\u6D88\u606F\u5C06\u4EE5\u7AD9\u5185\u4FE1\u7684\u5F62\u5F0F\u901A\u77E5",
          checked: true
        },
        {
          title: "\u7CFB\u7EDF\u6D88\u606F",
          illustrate: "\u7CFB\u7EDF\u6D88\u606F\u5C06\u4EE5\u7AD9\u5185\u4FE1\u7684\u5F62\u5F0F\u901A\u77E5",
          checked: true
        },
        {
          title: "\u5F85\u529E\u4EFB\u52A1",
          illustrate: "\u5F85\u529E\u4EFB\u52A1\u5C06\u4EE5\u7AD9\u5185\u4FE1\u7684\u5F62\u5F0F\u901A\u77E5",
          checked: true
        }
      ]);
      function _(p, r) {
        S(`${r.title}\u8BBE\u7F6E\u6210\u529F`, {
          type: "success"
        });
      }
      return (p, r) => {
        const u = c("el-text"), m = c("el-switch"), h = c("el-divider");
        return o(), n("div", {
          class: V([
            "min-w-[180px]",
            b(y)() ? "max-w-[100%]" : "max-w-[70%]"
          ])
        }, [
          U,
          (o(true), n(k, null, w(i.value, (e, f) => (o(), n("div", {
            key: f
          }, [
            t("div", q, [
              t("div", z, [
                t("p", null, d(e.title), 1),
                t("p", A, [
                  l(u, {
                    class: "mx-1",
                    type: "info"
                  }, {
                    default: g(() => [
                      C(d(e.illustrate), 1)
                    ]),
                    _: 2
                  }, 1024)
                ])
              ]),
              l(m, {
                modelValue: e.checked,
                "onUpdate:modelValue": (a) => e.checked = a,
                "inline-prompt": "",
                "active-text": "\u662F",
                "inactive-text": "\u5426",
                onChange: (a) => _(a, e)
              }, null, 8, [
                "modelValue",
                "onUpdate:modelValue",
                "onChange"
              ])
            ]),
            l(h)
          ]))), 128))
        ], 2);
      };
    }
  });
  F = N(D, [
    [
      "__scopeId",
      "data-v-36bd12eb"
    ]
  ]);
}));
export {
  __tla,
  F as default
};
